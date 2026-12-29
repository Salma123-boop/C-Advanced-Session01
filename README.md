# Advanced C# - Assignment 4 (Generics)

### Q1: What is a generic class? Why use generics?
A generic class is a class that defines placeholders (type parameters) for the data types it works with, instead of specifying concrete types like `int` or `string`. The actual type is provided when an instance of the class is created.

**Why use generics:**
* **Type Safety:** Errors are caught at compile time instead of runtime.
* **Performance:** Avoids boxing and unboxing for value types (unlike using `object`).
* **Code Reusability:** Write the logic once and reuse it with any data type.

---

### Q3: What are multiple type parameters?
Multiple type parameters allow a generic class or method to work with more than one unspecified data type at the same time (e.g., `Dictionary<TKey, TValue>`).

---

### Q4: What is a generic method?
A generic method is a method that declares its own type parameter(s), allowing it to operate on different types without needing the enclosing class to be generic.

---

### Q6: What is a generic interface?
A generic interface defines a contract using type parameters so that implementing classes can specify the exact type they operate on, while keeping strong type safety.

---

### Q7: What is the `struct` constraint?
The `struct` constraint (`where T : struct`) restricts the type argument to be a non-nullable value type (like `int`, `double`, `DateTime`, or custom structs).

---

### Q8: What is the `class` constraint?
The `class` constraint (`where T : class`) restricts the type argument to be a reference type (classes, interfaces, delegates, or arrays).

---

### Q9: What is the `new()` constraint?
The `new()` constraint (`where T : new()`) requires the type argument to have a public parameterless constructor, allowing the generic class or method to instantiate `T` using `new T()`.

---

### Q10: What is the interface constraint?
The interface constraint restricts the type argument to types that implement a specific interface, allowing you to call the interface's members on variables of type `T`.

---

### Q11: What is the base class constraint?
The base class constraint restricts the type argument to be a specific base class or any class that inherits from it.

---

### Q12: How do you apply multiple constraints?
You apply multiple constraints by separating them with commas after the `where T :` clause. When combined, the `new()` constraint must always come last, and `class`/`struct`/base class must come first.

---

### Q13: What does the `default` keyword do in generics?
The `default` keyword (or `default(T)`) returns the default value for any unknown type `T`:
* `null` for reference types.
* `0` for numeric value types.
* `false` for `bool`.
* All fields zeroed/null for custom `struct` types.

---

### Q15: What is covariance? Explain the `out` keyword.
Covariance allows you to use a more derived (specific) type than originally specified. It is enabled using the `out` keyword on a generic type parameter in interfaces or delegates, meaning `T` can only be used in **output positions** (return types, read-only properties).

---

### Q16: What is contravariance? Explain the `in` keyword.
Contravariance allows you to use a less derived (more general) type than originally specified. It is enabled using the `in` keyword on a generic type parameter in interfaces or delegates, meaning `T` can only be used in **input positions** (method parameters).

---

### Q17: What is the difference between covariance and contravariance?

| Feature | Covariance (`out`) | Contravariance (`in`) |
| :--- | :--- | :--- |
| **Direction** | More derived -> Less derived (e.g., `string` to `object`) | Less derived -> More derived (e.g., `object` to `string`) |
| **Keyword** | `out` | `in` |
| **Usage** | Output positions (return types) | Input positions (method parameters) |
| **Example** | `IEnumerable<out T>` | `IComparer<in T>`, `Action<in T>` |

---

### Q18: How do static members work in generic types?
In generic types, each **closed generic type** gets its own separate copy of static fields and properties. For example, `Counter<int>.Count` and `Counter<string>.Count` are completely independent and do not share the same memory.

---

### Q19: How can you inherit from a generic class?
There are three ways to inherit from a generic class:
1. **Inherit with a concrete type:** `public class IntContainer : Container<int> { }`
2. **Inherit and remain generic:** `public class CustomContainer<T> : Container<T> { }`
3. **Inherit and add new type parameters:** `public class TaggedContainer<T, TTag> : Container<T> { public TTag Tag { get; set; } }`
