Let's start with the list of required tools, before cloning, building and running the obligatory **HelloWorld** example.

0. Tools
  * git
  * mono (http://www.mono-project.com/download/#download-lin)
  * F# (http://fsharp.org/use/linux/)
  * (optional) Visual Studio Code (https://code.visualstudio.com/Download)
    * extensions: Ionide-fsharp, Ionide-FAKE, Ionide-Paket

0. Clone
  ```
  > git clone https://github.com/aardvarkplatform/aardvark.docs.git
  ```
  
0. Build
  ```
  > cd aardvark.docs
  > ./build.sh
  ```
  
0. Run
  ```
  > bin/Release/HelloWorld.exe
  ```

0. Look at the source code
  ```
  > code . src/HelloWorld/Program.fs
  ```