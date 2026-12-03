module FSharp.Idioms.JsonString

/// JSON格式加引号：xyz -> "xyz"
val quote: value: string -> string

/// JSON格式去引号: "xyz" -> xyz
val unquote: literal: string -> System.String
