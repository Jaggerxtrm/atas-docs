using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Windows.Media;
using ATAS.Indicators;
using ATAS.Indicators.Technical;
using ATAS.Strategies.Chart;
using OFT.Attributes;
using System.Collections.Generic;
using System.Linq;
using ATAS.Indicators.Drawing;
using OFT.Localization;
using ATAS.DataFeedsCore;
using Utils.Common.Logging;

namespace TestStrategy
{
    [DisplayName("Delta Analysis Strategy")]
    [Description("A strategy that analyzes delta movements relative to standard deviation bands. " +
                "Generates signals when delta crosses the bands, with options for normal or fade mode.")]
    public class MyFirstStrategy : ChartStrategy
    {
        private CandleDataSeries deltaSeries = new("RenderSeries", Strings.Candles)
        {
            UseMinimizedModeIfEnabled = true,
            ResetAlertsOnNewBar = true
        };
        private ValueDataSeries meanLine;
        private ValueDataSeries upperBand;
        private ValueDataSeries lowerBand;
        private List<decimal> deltaValues = new();
        private decimal mean;
        private decimal stdDev;
        private int lastCalculatedBar = -1;
        private DateTime lastDate = DateTime.MinValue;
        private int lookbackPeriod = 20;
        private decimal stdDevMultiplier = 2.0m;
        private decimal lastDelta = 0;
        private Dictionary<string, Order> _pendingOrders = new Dictionary<string, Order>();

        [DisplayName("Trade Volume")]
        [Description("Number of contracts to trade per position")]
        [Range(0.1, 1000)]
        [OFT.Attributes.Parameter]
        public decimal Volume { get; set; } = 1;

        [DisplayName("Lookback Period")]
        [Description("Number of bars to analyze for calculating mean and standard deviation")]
        [Range(5, 200)]
        [OFT.Attributes.Parameter]
        public int LookbackPeriod
        {
            get => lookbackPeriod;
            set
            {
                if (value != lookbackPeriod)
                {
                    lookbackPeriod = Math.Max(5, Math.Min(200, value));
                    deltaValues.Clear();
                    RecalculateValues();
                }
            }
        }

        [DisplayName("StdDev Multiplier")]
        [Description("Multiplier for standard deviation bands - higher values create wider bands")]
        [Range(0.1, 5.0)]
        [OFT.Attributes.Parameter]
        public decimal StdDevMultiplier
        {
            get => stdDevMultiplier;
            set
            {
                if (value != stdDevMultiplier)
                {
                    stdDevMultiplier = Math.Max(0.1m, Math.Min(5.0m, value));
                    RecalculateValues();
                }
            }
        }

        [DisplayName("Reset Daily")]
        [Description("Reset calculations at the start of each trading day for fresh analysis")]
        [OFT.Attributes.Parameter]
        public bool ResetDaily { get; set; } = true;

        [DisplayName("Fade Mode")]
        [Description("When enabled, takes opposite positions from standard signals (fades the moves)")]
        [OFT.Attributes.Parameter]
        public bool FadeMode { get; set; } = false;

        [Display(ResourceType = typeof(Strings),
            Name = "ClosePositionOnStopping",
            Description = "Automatically close any open position when the strategy stops",
            Order = 40)]
        [OFT.Attributes.Parameter]
        public bool ClosePositionOnStopping { get; set; } = true;

        public MyFirstStrategy()
            : base(true)
        {
            Panel = IndicatorDataProvider.NewPanel;

            DataSeries[0] = deltaSeries;

            meanLine = new ValueDataSeries("Mean")
            {
                Color = Colors.Yellow,
                Width = 1,
                VisualType = VisualMode.Line
            };
            DataSeries.Add(meanLine);

            upperBand = new ValueDataSeries("Upper Band")
            {
                Color = Colors.Red,
                Width = 1,
                VisualType = VisualMode.Line
            };
            DataSeries.Add(upperBand);

            lowerBand = new ValueDataSeries("Lower Band")
            {
                Color = Colors.Red,
                Width = 1,
                VisualType = VisualMode.Line
            };
            DataSeries.Add(lowerBand);

            DataSeries.ForEach(x => x.IsHidden = false);
        }

        protected override void OnCalculate(int bar, decimal value)
        {
            if (bar == 0)
            {
                deltaSeries.Clear();
                return;
            }

            var candle = GetCandle(bar);
            if (candle == null)
                return;

            // Check for day change
            if (ResetDaily && lastDate.Date != candle.Time.Date)
            {
                deltaValues.Clear();
                mean = 0;
                stdDev = 0;
                lastDate = candle.Time.Date;
            }

            // Set OHLC values for the delta candle
            deltaSeries[bar].High = candle.MaxDelta;
            deltaSeries[bar].Low = candle.MinDelta;
            deltaSeries[bar].Open = 0;
            deltaSeries[bar].Close = candle.Delta;

            decimal delta = candle.Delta;
            
            // Update delta values list
            if (bar != lastCalculatedBar || bar == CurrentBar - 1)
            {
                if (bar != lastCalculatedBar)
                {
                    deltaValues.Add(delta);
                    if (deltaValues.Count > LookbackPeriod)
                        deltaValues.RemoveAt(0);
                    lastCalculatedBar = bar;
                }
                else if (deltaValues.Count > 0)
                {
                    deltaValues[deltaValues.Count - 1] = delta;
                }

                // Calculate statistics
                if (deltaValues.Count >= 2)
                {
                    // Calculate mean and standard deviation
                    mean = deltaValues.Average();
                    var sumSquares = deltaValues.Sum(d => (d - mean) * (d - mean));
                    stdDev = (decimal)Math.Sqrt((double)(sumSquares / deltaValues.Count));

                    // Set indicator lines
                    meanLine[bar] = mean;
                    upperBand[bar] = mean + (StdDevMultiplier * stdDev);
                    lowerBand[bar] = mean - (StdDevMultiplier * stdDev);

                    // Only process trading signals if we can trade and it's the current bar
                    if (CanProcess(bar) && bar == CurrentBar - 1)
                    {
                        // Check for pending orders
                        if (_pendingOrders.Count == 0)
                        {
                            // StdDev Cross signals
                            if (lastDelta < upperBand[bar] && delta >= upperBand[bar])
                            {
                                var direction = FadeMode ? OrderDirections.Sell : OrderDirections.Buy;
                                _ = ProcessSignalAsync(direction);
                            }
                            else if (lastDelta > lowerBand[bar] && delta <= lowerBand[bar])
                            {
                                var direction = FadeMode ? OrderDirections.Buy : OrderDirections.Sell;
                                _ = ProcessSignalAsync(direction);
                            }
                        }
                    }

                    lastDelta = delta;
                }
                else
                {
                    meanLine[bar] = 0;
                    upperBand[bar] = 0;
                    lowerBand[bar] = 0;
                }
            }
        }

        protected override void OnStopping()
        {
            if (CurrentPosition != 0 && ClosePositionOnStopping)
            {
                _ = ProcessClosePositionAsync();
            }
            base.OnStopping();
        }

        protected override void OnStarted()
        {
            base.OnStarted();
        }

        protected override void OnInitialize()
        {
            deltaSeries.Clear();
            deltaValues.Clear();
            lastCalculatedBar = -1;
            lastDate = DateTime.MinValue;
            mean = 0;
            stdDev = 0;
            lastDelta = 0;
            _pendingOrders.Clear();
            base.OnInitialize();
        }

        protected override void OnNewOrder(Order order)
        {
            base.OnNewOrder(order);
            if (order?.Id != null && !_pendingOrders.ContainsKey(order.Id))
                _pendingOrders.Add(order.Id, order);
        }

        protected override void OnOrderChanged(Order order)
        {
            base.OnOrderChanged(order);
            
            if (order?.Id == null)
                return;
                
            switch (order.Status())
            {
                case OrderStatus.Filled:
                    _pendingOrders.Remove(order.Id);
                    this.LogInfo($"Order {order.Id} filled: Direction={order.Direction}, Quantity={order.QuantityToFill}");
                    break;
                    
                case OrderStatus.Canceled:
                    _pendingOrders.Remove(order.Id);
                    this.LogInfo($"Order {order.Id} canceled: Direction={order.Direction}");
                    break;
                    
                case OrderStatus.PartlyFilled:
                    this.LogInfo($"Order {order.Id} partially filled: Direction={order.Direction}, Unfilled={order.Unfilled}");
                    break;
            }
        }

        private async Task ProcessSignalAsync(OrderDirections direction)
        {
            try
            {
                await OpenPositionAsync(direction);
            }
            catch (Exception ex)
            {
                this.LogInfo($"Failed to process signal: {ex.Message}");
            }
        }

        private async Task ProcessClosePositionAsync()
        {
            try
            {
                await ClosePositionAsync();
            }
            catch (Exception ex)
            {
                this.LogInfo($"Failed to process close position: {ex.Message}");
            }
        }

        private async Task OpenPositionAsync(OrderDirections direction)
        {
            try
            {
                var order = new Order
                {
                    Portfolio = Portfolio,
                    Security = Security,
                    Direction = direction,
                    Type = OrderTypes.Market,
                    QuantityToFill = Volume
                };

                await OpenOrderAsync(order);
                this.LogInfo($"Order placed successfully: Direction={direction}, Volume={Volume}");
            }
            catch (Exception ex)
            {
                this.LogInfo($"Failed to open position: {ex.Message}");
            }
        }

        private async Task ClosePositionAsync()
        {
            if (CurrentPosition == 0)
                return;

            try
            {
                var order = new Order
                {
                    Portfolio = Portfolio,
                    Security = Security,
                    Direction = CurrentPosition > 0 ? OrderDirections.Sell : OrderDirections.Buy,
                    Type = OrderTypes.Market,
                    QuantityToFill = Math.Abs(CurrentPosition)
                };

                await OpenOrderAsync(order);
                this.LogInfo($"Close position order placed successfully: Volume={Math.Abs(CurrentPosition)}");
            }
            catch (Exception ex)
            {
                this.LogInfo($"Failed to close position: {ex.Message}");
            }
        }
    }
}