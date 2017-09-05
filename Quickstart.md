Let's start with the list of required tools, before cloning, building and running the obligatory **HelloWorld** example.

|         | **Windows**  | **Linux**    |
|:--------|:---------| :--------|
|**Tools**|          | [**mono**](http://www.mono-project.com/download/#download-lin)|
|         | [**git**](https://git-scm.com/download/win)|**git** |
|         | [**F#**](https://www.microsoft.com/en-us/download/details.aspx?id=48179) and [instructions](http://fsharp.org/use/windows)| [**F#**](http://fsharp.org/use/linux/)
| (optional) |  [Visual Studio Code](https://code.visualstudio.com/) | [Visual Studio Code](https://code.visualstudio.com/)
| needed extensions | Ionide-fsharp, Ionide-FAKE, Ionide-Paket | Ionide-fsharp, Ionide-FAKE, Ionide-Paket|
| | |
|**1. Clone**|`> git clone https://github.com/aardvarkplatform/aardvark.docs.git`|`> git clone https://github.com/aardvarkplatform/aardvark.docs.git`|
|**2. Build** | `> cd aardvark.docs` | `> cd aardvark.docs` |
| | `> build` | `> ./build.sh`|
|**3. Run** | `> bin\Release\HelloWorld.exe` | `> cd bin/Debug`|
|           |                                | `> mono HelloWorld.exe`|
|**4. Source code**| `> code . src\HelloWorld\Program.fs`| `> code . src/HelloWorld/Program.fs`|