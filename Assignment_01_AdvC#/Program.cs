namespace Assignment_01_AdvC_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            //Generics allow you to define type-safe classes, interfaces, methods,
            //and delegates without committing to a specific data type

            // why use:
            // Type Safety: Compile-time type checking 
            // Performance : No boxing
            // Code Reuse : One implementation for all types
            #endregion

            #region Q2
            //class Container
            #endregion

            #region Q3
            //Generic classes can have multiple type parameters.
            // example ==> Pair class
            #endregion

            #region Q4
            //generic method declares its own type parameters
            //It can exist in both generic and nongeneric classes

            // example ==> class Utility
            #endregion

            #region Q5
            // FindMax in utility class
            #endregion

            #region Q6
            // Generic interfaces define contracts with type parameters
            // Classes implementing them specify the actual types

            //example ==> IRepository.cs
            #endregion

            #region Q7
            //struct constraint :where T is a struct restricts T to value types only 
            // example ==> MyClass.cs
            #endregion

            #region Q8
            //class constraint : where T is a class restricts T to reference types only
            //example ==> MyClass2.cs
            #endregion

            #region Q9
            //where T : new() requires T to have a public parameterless constructor
            //example ==> Factory.cs
            #endregion

            #region Q10
            //where T : IInterface requires T to implement a specific interface
            //example ==>  MyClass3.cs 

            #endregion

            #region Q11
            // where T : BaseClass requires T to inherit from a specific base class
            // example ==> MyClass4.cs  and Animal 
            #endregion

            #region Q12
            // write more than one constraint using comma (,)
            // example ==> public class MyClass<T> where T : class, new(){}

            #endregion

            #region Q13
            //default(T) or default returns the default value for type T: null for reference types,
            //0/false for value types.
            #endregion

            #region Q14
            //example ==> safelist.cs 

            //SafeList<int> list = new SafeList<int>();
            //list.Add(5);
            //list.Add(10);
            //Console.WriteLine(list.GetItemAt(0));
            //Console.WriteLine(list.GetItemAt(5));
            #endregion

            #region Q15
            //Covariance allows you to use a more derived type than originally specified.
            //Marked with out keyword T can only appear in output positions

            #endregion

            #region Q16
            //Contravariance allows you to use a less derived type than originally specified.
            //Marked with in keyword T can only appear in input positions.
            #endregion

            #region Q17
            //Covariance: Allows using a more derived type than originally specified
            //Keyword: out; Used in output positions (return types)

            //Contravariance: Allows using a less derived type (base type) than originally specified
            ////Keyword: in ; Used in input positions (method parameters)
            #endregion

            #region Q18
            //Each closed generic type has its own copy of static fields
            //List<int> and List<string> have separate static data
            // example ==> MyClass<int> and MyClass<string> are treated as different types
            #endregion

            #region Q19
            //Generic classes can inherit from other generic or non-generic classes.
            //Several patterns are possible
            //Inherit and Pass Type Parameter(class Derived<T> : Base<T> { }) ,
            //Inherit with Concrete Type (class Derived : Base<int> { }) ,
            //Add New Type Parameter (class Derived<T, U> : Base<T> { })
            #endregion

            #region Q20
            // cache.cs
            #endregion
        }
    }
}
