# Assignment 03 — Theoretical Questions

## Q1. Overloading, Overriding, and Binding

**Method overloading** means defining methods with the same name in one class but different parameter lists. The compiler chooses which overload to call from the arguments, so this is resolved at compile time.

**Method overriding** means a derived class provides a new implementation of an inherited `virtual` or `abstract` method with the same signature. The method that runs is selected from the object's actual type at runtime.

**Static binding** resolves a method call at compile time, based on the declared types and method signature. **Dynamic binding** resolves a virtual method call at runtime, based on the actual object type.

## Q2. Sealed Classes and Methods

A class marked `sealed` cannot be used as a base class. A sealed class prevents inheritance from that class.

A **sealed class** prevents deriving any new class from it. A **sealed method** is an override in a derived class that prevents classes further down the inheritance chain from overriding that method again.

A sealed method cannot be overridden again because `sealed` closes that virtual override point for further derived classes.
