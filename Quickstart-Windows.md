Let's start with the list of required tools, before cloning, building and running the obligatory **HelloWorld** example.

0. Tools
  * git ([download](https://git-scm.com/download/win))
  * F# ([download](https://www.microsoft.com/en-us/download/details.aspx?id=48179), [instructions](http://fsharp.org/use/windows))
  * Visual Studio Code ([download](https://code.visualstudio.com/))
    * extensions: Ionide-fsharp, Ionide-FAKE, Ionide-Paket

0. Clone
  ```
  > git clone https://github.com/aardvarkplatform/aardvark.docs.git
  ```
  
0. Build
  ```
  > cd aardvark.docs
  > build
  ```
  
0. Run
  ```
  > bin\Release\HelloWorld.exe
  ```

0. Look at the source code
  ```
  > code . src\HelloWorld\Program.fs
  ```