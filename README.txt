Assignment 03 - Smart Delivery Management System

Part 01: Theoretical Questions

Question 1: Overloading, Overriding, and Binding

a) What is the difference between Method Overloading and Method Overriding?

Method Overloading means writing more than one method with the same name in the same class, but with different parameters (different number, type, or order). The return type alone cannot distinguish them. It is resolved by the compiler at compile time.

Method Overriding means a derived class provides its own implementation of a method that is already defined in the base class. The base method must be virtual, abstract, or override, and the derived method uses the override keyword. The name, return type, and parameters must be exactly the same. It is resolved at run time.

b) What is the difference between Static Binding and Dynamic Binding?

Static Binding (early binding) means the method to call is decided at compile time based on the reference type (the variable type). It is used with method overloading, method hiding (new), non-virtual methods, and static methods.

Dynamic Binding (late binding) means the method to call is decided at run time by the CLR based on the actual object in memory. It is used with virtual and override methods, abstract methods, and interface methods. It is what makes polymorphism work.

Question 2: Sealed Classes and Methods

a) What is the purpose of the sealed keyword when applied to a class?

A sealed class cannot be inherited. It stops the inheritance chain, protects the class behavior from being changed through inheritance, and shows that the class was never meant to be extended. Example: string is a sealed class.

b) What is the difference between a sealed class and a sealed method?

A sealed class blocks inheritance completely, so no class can derive from it. A sealed method only blocks further overriding of that one method. The class that contains a sealed method can still be inherited, and its other methods can still be overridden.

c) Can a sealed method be overridden? Why?

No. A sealed method cannot be overridden again, and the compiler gives error CS0239. The sealed keyword always comes together with override in a derived class, and its purpose is to stop the override chain at that level.

Part 02: Practical

Project Structure

Driver.cs                          Driver class (DriverId, FullName, PhoneNumber)
DeliveryAddress.cs                 Struct kept as a value object
Shipment.cs                        Base class
StandardShipment.cs                Derived class
ExpressShipment.cs                 Derived class with ExtraFee
InternationalShipment.cs           Derived class with DestinationCountry and CustomsFee
PriorityInternationalShipment.cs   Derived from InternationalShipment, seals GenerateCustomsReport()
CompletedShipment.cs               Sealed class
DeliveryCenter.cs                  Container class with Driver property
DeliveryHelper.cs                  Static helper class
ConsoleInput.cs                    Input and validation helpers
Program.cs                         Main

Class Relationships

Shipment
    StandardShipment
    ExpressShipment
    InternationalShipment
        PriorityInternationalShipment
    CompletedShipment (sealed)

Design Explanation

1. Polymorphism
EstimatedCost became a virtual property, and PrintShipment() became a virtual method. Each derived class overrides EstimatedCost to calculate its own cost. The derived classes also customize the printed output through the PrintExtraDetails() hook.

2. Method Overloading
Shipment has two versions of UpdateWeight():
- UpdateWeight(newWeight) updates the shipment weight.
- UpdateWeight(newWeight, packingWeight) updates the weight after adding the extra packing weight.

3. Constructor Chaining
Every derived class calls the base Shipment constructor using : base(...) instead of repeating the initialization code.

4. Estimated Cost
Standard:       DeliveryFee + (Weight * 5)
Express:        DeliveryFee + (Weight * 5) + ExtraFee
International:  DeliveryFee + (Weight * 5) + CustomsFee

5. Class Relationships
Aggregation: DeliveryCenter has a Driver property. The driver can exist independently of the delivery center.
Composition: every Shipment owns exactly one DeliveryAddress. The address is st