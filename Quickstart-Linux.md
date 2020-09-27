Let's start with the list of required tools, before cloning, building and running the obligatory **HelloWorld** example.

0. Tools
  * git
  * [.NET Core SDK](dotnet-core-sdk)
  * (optional) Visual Studio Code ([download](https://code.visualstudio.com/Download))
    * extensions: Ionide-fsharp, Ionide-FAKE, Ionide-Paket

1. Clone
  ```shell
  $ git clone https://github.com/aardvarkplatform/aardvark.docs.git
  ```
  
2. Build
  ```shell
  $ cd aardvark.docs
  $ ./build.sh
  ```
  
3. Run
  ```shell
  $ dotnet run -c Release -p ./src/HelloWorld/HelloWorld.fsproj
  ```

4. Look at the source code
  ```shell
  $ code . src/HelloWorld/Program.fs
  ```

[dotnet-core-sdk]: https://dotnet.microsoft.com/download