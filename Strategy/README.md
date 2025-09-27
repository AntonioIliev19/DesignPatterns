# Strategy Pattern
### Motivation
Many algorithms can be decomposed into higher and lower level parts.

#### For example, making tea can be decomposed into:
* The process of making a hot beverage (boil water, pour into cup);
* Tea-specific things (put teabag into water)

#### The high level algorithm can then be reused for making coffee or hot chocolate.
- Supported by beverage-specific strategies

#### The Strategy Patterns enables the exact behavior of a system to be selected either at
 - run-time (dynamic)
 - compile-time (static)

Both can be seen in the StrategyDemo/Program.cs demo.
 
### Usage
Used quite a lot when it comes to equality and comparison.