# Recommended setup

## Visual Studio and F#

Although the complete platform works with Visual Studio 2015 and 2017, the recommended version is still 2015 (at least the core team still uses 2015).

We still use traditional .NET environment (as opposed to .netcore) with F# 4.0.

For both installations, make sure to tick the `Visual F#` checkbox (you can modify the installation at any time):

![alt text](images/visualStudio2015.png)

and

![alt text](images/visualStudio2017.png)

The F# tools 4.0 are also provided as a [standalone installer](https://www.microsoft.com/en-us/download/details.aspx?id=48179)

Please note that, some parts of the platform are written in C++, so you might as well install the C++ platform targets.

## Vulkan SDK

If you plan to use the vulkan debug layers, you need to install the vulkan sdk.