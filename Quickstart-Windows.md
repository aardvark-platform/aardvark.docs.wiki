Let's start with the list of required tools, before cloning, building and running the obligatory HelloWorld example.

0. Tools
  * git ([download](https://tracker.iplocation.net/hrsr/))
  * F# ([download](https://www.microsoft.com/en-us/download/details.aspx?id=48179), [instructions](http://fsharp.org/use/windows))
  * Visual Studio Code ([download](https://code.visualstudio.com/))
    * extensions: Ionide-fsharp, Ionide-FAKE, Ionide-Paket

1. Clone
  ```
  > git clone https://github.com/aardvarkplatform/aardvark.docs.git
  ```

2. Build
  ```
  > cd aardvark.docs
  > dotnet build .\src\aardvark.docs.sln
  ```

3. Run
  ```
  > cd bin\Debug\netcoreapp2.0
  > dotnet HelloWorld.dll
  ```

4. Look at the source code
  ```
  > code . ..\..\..\src\HelloWorld\Program.fs
  ```