module FSharp.Idioms.ComparisonActivePatterns

/// 大于等于
val inline (|GE|_|) : a: 'a -> x: 'a -> unit option when 'a: comparison

/// 大于
val inline (|GT|_|) : a: 'a -> x: 'a -> unit option when 'a: comparison

/// 小于等于
val inline (|LE|_|) : a: 'a -> x: 'a -> unit option when 'a: comparison

/// 小于
val inline (|LT|_|) : a: 'a -> x: 'a -> unit option when 'a: comparison

/// 不等于
val inline (|NE|_|) : a: 'a -> x: 'a -> unit option when 'a: equality

/// 等于
val inline (|EQ|_|) : a: 'a -> x: 'a -> unit option when 'a: equality
