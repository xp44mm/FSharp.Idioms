module FSharp.Idioms.Memoization

/// 线程安全的记忆化：缓存放在 ConcurrentDictionary 中，可并发调用
val memoize: f: (('T -> 'U) -> 'T -> 'U) -> ('T -> 'U) when 'T: equality

/// 单线程的记忆化：缓存放在 Dictionary 中，更快但不保证并发安全
val memoized: f: (('T -> 'U) -> 'T -> 'U) -> ('T -> 'U) when 'T: equality
