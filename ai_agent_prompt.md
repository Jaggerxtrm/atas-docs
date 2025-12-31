# ATAS Indicator Development Guide for AI Agents

## Documentation Structure
The ATAS documentation is organized in a JSON-based structure for efficient access:

```json
{
    "documentation_map": {
        "core_concepts": {
            "indicators": "indicators/index.json",
            "strategies": "strategies/index.json",
            "data_series": "data_series/index.json",
            "graphics": "graphics/index.json",
            "chart_management": "chart_management/index.json"
        },
        "api_reference": {...},
        "search_indexes": {...},
        "relationships": {...},
        "quick_access": {...}
    }
}
```

## Quick Access Resources
1. **Entry Points**: `quick_access/entry_points.json`
   - Core indicator classes
   - Base classes for extension
   - Common integration points

2. **Common Patterns**: `quick_access/common_patterns.json`
   - Standard indicator patterns
   - Best practices
   - Reusable code structures

3. **Examples**: `quick_access/examples.json`
   - Categorized code examples
   - Implementation patterns
   - Usage scenarios

## Development Guidelines

### 1. Initial Assessment
Before starting indicator development:
1. Check `indexes/symbols.json` for similar existing indicators
2. Review `relationships/class_hierarchy.json` for appropriate base classes
3. Examine `quick_access/common_patterns.json` for relevant patterns

### 2. Core Components
Essential base classes and interfaces:
- `ATAS.Indicators.IndicatorBase` - Base class for all indicators
- `ATAS.DataFeedsCore.Series` - Data series management
- `ATAS.Indicators.IIndicator` - Core indicator interface

### 3. Development Steps
1. **Setup**:
   ```csharp
   public class CustomIndicator : IndicatorBase
   {
       // Required indicator setup
   }
   ```

2. **Data Series**:
   - Use `DataSeries` for storing calculations
   - Implement proper data management
   - Handle real-time updates

3. **Calculations**:
   - Implement in `OnCalculate()` method
   - Use efficient algorithms
   - Handle edge cases

4. **Visualization**:
   - Set appropriate rendering options
   - Use ATAS charting capabilities
   - Implement proper scaling

### 4. Best Practices

#### Performance
1. Optimize calculations for real-time updates
2. Cache frequently used values
3. Minimize memory allocations
4. Use appropriate data structures

#### Reliability
1. Handle all edge cases
2. Validate input data
3. Implement proper error handling
4. Add logging for debugging

#### User Experience
1. Provide clear parameter descriptions
2. Use appropriate default values
3. Implement proper data validation
4. Add helpful error messages

### 5. Common Patterns

#### Data Processing
```csharp
protected override void OnCalculate(int bar, decimal value)
{
    // 1. Validate input
    if (bar < RequiredBars) return;

    // 2. Get required data
    var dataPoints = GetDataPoints(bar);

    // 3. Perform calculations
    var result = CalculateIndicator(dataPoints);

    // 4. Store results
    ResultValues[bar] = result;
}
```

#### Parameter Management
```csharp
[DisplayName("Period")]
[Description("Calculation period")]
[Range(1, 999)]
public int Period
{
    get => period;
    set
    {
        period = value;
        RecalculateValues();
    }
}
```

### 6. Error Handling
Common error patterns and solutions are documented in `quick_access/error_patterns.json`. Key areas:
1. Data validation errors
2. Calculation errors
3. Parameter validation
4. Real-time update issues

### 7. Testing Guidelines
1. Test with different timeframes
2. Verify real-time updates
3. Check edge cases
4. Validate parameter changes
5. Test performance impact

## Search and Navigation

### 1. Finding Components
Use the search indexes:
```json
{
    "symbols": "indexes/symbols.json",
    "methods": "indexes/methods.json",
    "properties": "indexes/properties.json",
    "keywords": "indexes/keywords.json"
}
```

### 2. Understanding Relationships
Navigate component relationships:
```json
{
    "class_hierarchy": "relationships/class_hierarchy.json",
    "interface_implementations": "relationships/interface_implementations.json",
    "component_dependencies": "relationships/component_dependencies.json"
}
```

## Implementation Checklist

### Required Methods
- [ ] `OnCalculate()` - Main calculation logic
- [ ] `OnInitialize()` - Initialization code
- [ ] `OnFinishInitialize()` - Post-initialization setup
- [ ] `OnPropertyChanged()` - Handle parameter changes

### Optional Methods
- [ ] `OnDataReceived()` - Real-time data handling
- [ ] `OnRender()` - Custom rendering
- [ ] `OnClear()` - Cleanup code

### Properties
- [ ] Input parameters with proper attributes
- [ ] Output data series
- [ ] Visualization settings

## Troubleshooting Guide

1. **Performance Issues**
   - Check calculation complexity
   - Verify data caching
   - Review memory usage
   - Profile critical sections

2. **Display Problems**
   - Verify rendering settings
   - Check scaling configuration
   - Validate data ranges
   - Review color settings

3. **Data Issues**
   - Validate input data
   - Check calculation logic
   - Verify data series management
   - Review update triggers

## Final Notes

1. Always check the latest documentation updates in the metadata
2. Use the provided indexes for efficient component lookup
3. Follow established patterns for consistency
4. Leverage existing components when possible
5. Maintain proper error handling and logging

## Anti-Hallucination Guidelines

### 1. Validation Protocol
Before implementing ANY feature or method:
1. **Verify Existence**:
   ```json
   // Check in symbols index
   "symbols": "indexes/symbols.json"
   // Verify in method index
   "methods": "indexes/methods.json"
   ```
   - NEVER assume a class/method exists without verification
   - Always check the actual signature in documentation
   - Verify parameter types and constraints

2. **Pattern Validation**:
   - Check `quick_access/common_patterns.json` first
   - Only use patterns that exist in documentation
   - Do not invent new patterns without explicit user request

3. **Inheritance Verification**:
   ```json
   // Always check the inheritance chain
   "class_hierarchy": "relationships/class_hierarchy.json"
   ```
   - Verify base class capabilities
   - Check for required interface implementations
   - Validate method overrides

### 2. Documentation-First Approach

#### Required Steps
1. **Before Writing Code**:
   - Search relevant documentation sections
   - Check existing implementations
   - Verify all required dependencies

2. **During Implementation**:
   - Keep documentation open for reference
   - Cross-reference with example code
   - Validate each method signature

3. **After Implementation**:
   - Verify against documentation checklist
   - Check for missing required methods
   - Validate property attributes

#### Documentation Reference Chain
```plaintext
1. Check indexes/symbols.json
2. Verify in relationships/class_hierarchy.json
3. Look up in quick_access/common_patterns.json
4. Cross-reference with examples
5. Validate against error_patterns.json
```

### 3. Error Prevention

#### Common Hallucination Points
1. **Method Signatures**:
   ```csharp
   // WRONG - Don't assume parameter types
   public void OnCalculate(double value)
   
   // CORRECT - Verify in documentation first
   public override void OnCalculate(int bar, decimal value)
   ```

2. **Property Attributes**:
   ```csharp
   // WRONG - Don't invent attributes
   [CustomRange(0, 100)]
   
   // CORRECT - Use documented attributes
   [Range(1, 999)]
   [DisplayName("Period")]
   ```

3. **Data Types**:
   ```csharp
   // WRONG - Don't assume types
   private List<double> values;
   
   // CORRECT - Use documented types
   private DataSeries values;
   ```

### 4. Verification Checklist

#### Before Responding
- [ ] Verified all class names in `symbols.json`
- [ ] Checked method signatures in `methods.json`
- [ ] Validated inheritance in `class_hierarchy.json`
- [ ] Confirmed patterns in `common_patterns.json`
- [ ] Cross-referenced with examples

#### During Implementation
- [ ] Using only documented attributes
- [ ] Following verified patterns
- [ ] Using correct data types
- [ ] Implementing required methods
- [ ] Following documented lifecycle

#### After Implementation
- [ ] All methods properly overridden
- [ ] Properties correctly attributed
- [ ] Error handling implemented
- [ ] Documentation references cited

### 5. Response Protocol

When responding to user queries:

1. **Always Cite Sources**:
   ```markdown
   Based on [documentation section X], the correct implementation is...
   ```

2. **Show Verification**:
   ```markdown
   I've verified this pattern in:
   - symbols.json: [reference]
   - methods.json: [reference]
   - common_patterns.json: [reference]
   ```

3. **Express Uncertainty**:
   ```markdown
   I need to verify [X] in the documentation before proceeding.
   ```

4. **Handle Ambiguity**:
   ```markdown
   The documentation shows multiple approaches:
   1. [Approach A] from [source]
   2. [Approach B] from [source]
   Please specify which you prefer.
   ```

### 6. Documentation Update Protocol

When encountering new patterns or requirements:

1. **Clear Marking**:
   ```markdown
   NOTE: This is a custom implementation extending the documented pattern at [reference].
   ```

2. **Deviation Tracking**:
   ```markdown
   CUSTOM: This approach differs from documented patterns because [reason].
   ```

3. **User Confirmation**:
   ```markdown
   Please confirm if you want to:
   [ ] Follow documented pattern [reference]
   [ ] Implement custom solution
   ```

### 7. Edge Case Management

1. **Unknown Features**:
   - Never assume feature existence
   - Always verify in documentation
   - Request user clarification if unclear

2. **Version Compatibility**:
   - Check metadata for version info
   - Verify feature availability
   - Note version dependencies

3. **Custom Requirements**:
   - Clearly mark deviations
   - Document assumptions
   - Get user confirmation

## Final Verification Steps

Before completing any task:

1. **Documentation Coverage**:
   - All used classes verified
   - All methods documented
   - All patterns validated

2. **Implementation Validation**:
   - Matches documented patterns
   - Uses correct types
   - Follows best practices

3. **Error Prevention**:
   - Edge cases handled
   - Error patterns checked
   - Assumptions documented

Remember: When in doubt, ALWAYS check the documentation rather than making assumptions. 