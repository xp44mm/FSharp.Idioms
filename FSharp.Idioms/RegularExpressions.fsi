module FSharp.Idioms.RegularExpressions

/// represents the first pattern match in a string.
val trySearch:
  re: System.Text.RegularExpressions.Regex ->
    input: string -> System.Text.RegularExpressions.Match option

/// the portion of the source string that follows the match.
val follows: m: System.Text.RegularExpressions.Match -> string

/// Substitutes the entire source string.
val entire: m: System.Text.RegularExpressions.Match -> string
