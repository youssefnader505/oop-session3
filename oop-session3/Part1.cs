// Q1. Overloading, Overriding, and Binding
//
// a) Difference between Method Overloading and Method Overriding:
// Overloading means defining multiple methods with the same name in the same class,
// but with different parameter lists (number, type, or order of parameters).
// Overriding means redefining an inherited virtual or abstract method in a derived class
// with the same signature and return type.
//
// b) Difference between Static Binding and Dynamic Binding:
// Static binding (early binding) is resolved by the compiler using the variable's declared type.
// Dynamic binding (late binding) is resolved at runtime using the object's actual type.
// Virtual methods in C# use dynamic binding.

// Q2. Sealed Classes and Methods
//
// a) Purpose of the sealed keyword when applied to a class:
// It prevents the class from being inherited by another class.
//
// b) Difference between a sealed class and a sealed method:
// A sealed class cannot be used as a base class.
// A sealed method is an inherited overridden method that cannot be overridden again
// by classes derived from the class that seals it.
//
// c) Can a sealed method be overridden?
// No. Once a virtual method is overridden and declared sealed in a derived class,
// further derived classes cannot override it.
