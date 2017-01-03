
## Prerequisites

### Windows
- Visual Studio 2015
- Visual FSharp Tools 4.0
    * see http://fsharp.org/use/windows/,
    * or download at https://www.microsoft.com/en-us/download/details.aspx?id=48179
- run build.cmd (this will install all dependencies)

### Linux
- install mono >= 4.2.3.0 (might work in older versions as well)
- install fsharp 4.0 (http://fsharp.org/use/linux/)
- run build.sh (this will install all dependencies)

## F# Interactive
In order to use F# Interactive make sure you are using the 64-bit version of fsi.exe (fsharpi.exe on linux).
For Windows, in order to use the Visual Studio integrated interactive shell, go to *Tools/Options/F# Tools* and set *64-bit F# Interactive* to true. On Linux, make sure to use a 64-bit Mono and all is fine.
