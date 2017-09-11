# DllNotFoundException: Unable to load DLL "DevIL.dll"

Simply call
```C#
Aardvark.Base.Aardvark.Init();
```
at the beginning of your program.

# Don't mix Paket and packages.config, e.g Visual Studio Nuget Package Manager

Required dependencies cannot be resolved if both paket.dependencies and packages.config exists. Instead, use only paket to add the required packages and remove all packages.config files
e.g move `<package id="xyz" version="1.0.0" targetFramework="net452" />` from the packages.config to `nuget xyz ~> 1.0.0` in the paket.dependencies
