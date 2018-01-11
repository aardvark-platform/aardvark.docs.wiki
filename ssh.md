## git-ssh-build interation

Our build script provides mechanisms for pushing packages. This requires proper ssh setup. 

## Preparations for pushing packages

...

### Tortoise git

when installing tortoisegit make sure not to use plink authentication, since openssh needs to be available from command line anyway.
see: [stack overflow](https://stackoverflow.com/questions/13516119/tortoisegit-with-openssh-key-not-authenticating-using-ssh-agent)

![](https://i.stack.imgur.com/FHPmP.png)