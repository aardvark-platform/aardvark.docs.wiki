## MSBuild prints strange error messages

When building, msbuild complains about import attribues as such: ```...The value "" of the "Project" attrib
ute in element <Import> is invalid....```
The complete log could look like:
```Building project: src/aardvark.docs.sln
  C:\Program Files (x86)\Microsoft Visual Studio\2017\Professional\MSBuild\15.0\Bin\MSBuild.exe  src/aardvark.docs.sln /t:Build /m  /nodeReuse:False  /v:m  /p:RestorePackages="False" /p:OutputPath="C:\Users\Harald\Desktop\aardvark.docs\bin\Release" /p:Configuration="Release" /p:VisualStudioVersion="15.0" /logger:Fake.MsBuildLogger+ErrorLogger,"C:\Users\Harald\Desktop\aardvark.docs\packages\build\FAKE\tools\FakeLib.dll"
Microsoft (R) Build Engine version 15.5.180.51428 for .NET Framework
Copyright (C) Microsoft Corporation. All rights reserved.

C:\Users\Harald\Desktop\aardvark.docs\src\Utils\Utils.fsproj(56,3): error MSB4020: The value "" of the "Project" attrib
ute in element <Import> is invalid.
C:\Users\Harald\Desktop\aardvark.docs\src\AdaptiveWorld\AdaptiveWorld.fsproj(56,3): error MSB4020: The value "" of the
"Project" attribute in element <Import> is invalid.```