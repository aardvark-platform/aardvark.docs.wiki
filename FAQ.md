# General Aardvark

## Aardvark.Rendering.NanoVg
... is no longer supported. Use `sg.text` instead.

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

## Ag.initialize (or something else) fails to load FSharp.Core dll

``FileLoadException: Could not load file or assembly 'FSharp.Core, Version=4.4.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a' or one of its dependencies. The located assembly's manifest definition does not match the assembly reference. (Exception from HRESULT: 0x80131040)``

Solution:
 - add an explicit paket reference FSharp.Core ~> 4.0.0
 - do paket install
 - check if you have wrong assembly binding redirect in your program

