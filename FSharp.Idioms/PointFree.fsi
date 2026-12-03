module FSharp.Idioms.PointFree

/// 交换二元函数的前两个参数顺序：flip g x y = g y x
val flip: g: ('a -> 'b -> 'c) -> x: 'b -> y: 'a -> 'c

/// 先执行副作用，再原样返回输入
val tap: exec: ('a -> unit) -> x: 'a -> 'a

/// 两个谓词都成立
val both: f: ('a -> bool) -> g: ('a -> bool) -> x: 'a -> bool

/// 两个谓词任一成立
val either: f: ('a -> bool) -> g: ('a -> bool) -> x: 'a -> bool

/// 谓词取反
val complement: f: ('a -> bool) -> ('a -> bool)

///两个输入值，结果总是第一个值
val always: x: 'a -> 'b -> 'a

/// 恒真谓词
val truthy<'b> : ('b -> bool)

/// 恒假谓词
val falsy<'b> : ('b -> bool)

/// 按谓词在两条分支中二选一
val ifElse:
  predicate: ('a -> bool) ->
    onTrue: ('a -> 'b) -> onFalse: ('a -> 'b) -> x: 'a -> 'b

/// if not pred then nochange else .
val case: predicate: ('a -> bool) -> onTrue: ('a -> 'a) -> ('a -> 'a)

/// if pred=true then onTrue x else nochange.
val unless: predicate: ('a -> bool) -> onFalse: ('a -> 'a) -> ('a -> 'a)

/// 按条件列表顺序匹配，取第一个成立的分支
val cond: ls: (('a -> bool) * ('a -> 'b)) list -> x: 'a -> 'b

/// 把值包成无参函数，延迟取值
val thunk: x: 'a -> unit -> 'a

/// 二元函数改写成接受二元组的函数
val tuple2: fn: ('a -> 'b -> 'c) -> a: 'a * b: 'b -> 'c

/// 三元函数改写成接受三元组的函数
val tuple3: fn: ('a -> 'b -> 'c -> 'd) -> a: 'a * b: 'b * c: 'c -> 'd

/// 四元函数改写成接受四元组的函数
val tuple4:
  fn: ('a -> 'b -> 'c -> 'd -> 'e) -> a: 'a * b: 'b * c: 'c * d: 'd -> 'e

/// 五元函数改写成接受五元组的函数
val tuple5:
  fn: ('a -> 'b -> 'c -> 'd -> 'e -> 'f) ->
    a: 'a * b: 'b * c: 'c * d: 'd * e: 'e -> 'f

/// 接受二元组的函数柯里化
val curry2: fn: ('a * 'b -> 'c) -> a: 'a -> b: 'b -> 'c

/// 接受三元组的函数柯里化
val curry3: fn: ('a * 'b * 'c -> 'd) -> a: 'a -> b: 'b -> c: 'c -> 'd

/// 接受四元组的函数柯里化
val curry4:
  fn: ('a * 'b * 'c * 'd -> 'e) -> a: 'a -> b: 'b -> c: 'c -> d: 'd -> 'e

/// 接受五元组的函数柯里化
val curry5:
  fn: ('a * 'b * 'c * 'd * 'e -> 'f) ->
    a: 'a -> b: 'b -> c: 'c -> d: 'd -> e: 'e -> 'f

/// 用同一个参数连续调用函数两次：twice fn a = fn a a
val twice: fn: ('a -> 'a -> 'b) -> a: 'a -> 'b
