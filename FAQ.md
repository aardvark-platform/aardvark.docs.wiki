# General Aardvark
## DllNotFoundException: Unable to load DLL "DevIL.dll"

Simply call
```C#
Aardvark.Base.Aardvark.Init();
```
at the beginning of your program.

## Don't mix Paket and packages.config, e.g Visual Studio Nuget Package Manager

Required dependencies cannot be resolved if both paket.dependencies and packages.config exists. Instead, use only paket to add the required packages and remove all packages.config files
e.g move `<package id="xyz" version="1.0.0" targetFramework="net45" />` from the packages.config to `nuget xyz ~> 1.0.0` in the paket.dependencies

# FSharp
## Error: This code is not sufficiently generic. The type variable 'a when 'a : equality could not be generalized because it would escape its scope

Error can occur when a generic class depends on a Typ that contains a static member function, and that static function is used in the generic class.

Example:
```#F
type Model<'a when 'a : equality> =
    {
        show : bool
    }
    static member setShow b a = {a with show = b}

type MModel<'a when 'a : equality> (initial : Model<'a>) = 
    let mutable model = intial

    member x.SetShow(value) = model <- model |> Model<'a>.setShow value
```
Solution:
```F#
    static member inline setShow b a = {a with show = b}
```
The problem seems to be that in the case of the non-inlined static version, the function is considered in a global scope, and hence cannot be resolved in the scope of the class MModel. Through inlining the static function, it will be resolved locally, where the code is copied to.