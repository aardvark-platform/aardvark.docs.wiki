This page is a central hub linking to all information necessary to program within the Aardvark platform, e.g. language resources, tutorials, and installation guides.

# Functional Programming and F#

Aardvark is mainly programmed in F#, a functional programming language. Hence, it is often said one has to 'unlearn' imperative programming styles and object oriented thinking. [F# for Fun and Profit](https://fsharpforfunandprofit.com/) gives a great and complete overview of F# and also elaborates on [why](https://fsharpforfunandprofit.com/why-use-fsharp/) to use it. This is not about learning a new language, this is about evolving a new way to think, a new way to approach problems, and only ultimately expressing this in a new programming language.

Good starting points are the following two talks [functional design principles](https://fsharpforfunandprofit.com/fppatterns/) and [a functional approach to domain driven design](https://fsharpforfunandprofit.com/ddd/). After getting an idea about the functional paradigms we can dive more into the syntax and language functions covered in the written series.

For programming web-based GUI elements within the Aardvark platform, it is important to know your way around web technologies, such as, HTML, CSS, SVG, and JavaScript. There is no really useful complete tutorial resource for our needs, so we will explain these parts by example in later sections. For most of our visible UI parts we found [Semantic UI] (https://semantic-ui.com/) very useful, but you could use any other UI library together with Aardvark.

# Unidirectional Data Flow

## ELM Architecture

[ELM Architecture](https://guide.elm-lang.org/architecture/)

## 'Model-Update-View': Apps in Aardvark

## Views in Aardvark

Besides the architecture of ELM we were also inspired by ELMs way of constructing DOM (Document Object Model) elements, such as divs, buttons, and unordered lists.

Compare ELM

```
div [class "ui"]
    [ button [ onClick Decrement ] [ text "-" ],
      button [ onClick Increment ] [ text "+" ],
      div [] [ text (toString model) ]
    ]
```

to Aardvark.UI

```
div [attribute "class" "ui"]
    [ button [ onClick Decrement ] [ text "-" ];
      button [ onClick Increment ] [ text "+" ];
      div [] [ Increment.text model ]
    ]
```

This allows us to emit HTML code for our views directly from F# code. A list of all available tags can be found [here](https://rawgit.com/vrvis/aardvark.media/docs/docs/api/Aardvark.UI/aardvark-ui-static.html).

(Example View Functions)

## Composing apps

## The Mod System

* mods
* adaptive

* MModels for 3D view
* MModels for GUI views (AttributeMaps)
* adaptive pendants of datastructures (alist, aset, amap, ...)



# Setting up Aardvark

## Aardvark Architecture/ Repositories (not all, just renderer, media/UI, applications)

* Hands On with Aardvark
* Development Environment
* Development Tools

## Tools / Concepts

* Git
* Paket
  * build
  * build -install
  * build -addsource
* myGet
