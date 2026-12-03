[<RequireQualifiedAccess>]
module FSharp.Idioms.List

/// 对每个元素执行副作用，原样返回原列表
val tap: f: ('a -> unit) -> source: 'a list -> 'a list

/// 带索引对每个元素执行副作用，原样返回原列表
val tapi: f: (int -> 'a -> unit) -> source: 'a list -> 'a list

/// 数组逆序转成列表
val ofRevArray: source: 'a array -> 'a list

/// 将键值对列表转化为Map，键可能重复的，相同键的值收集到列表中。
val toMap: pairs: ('k * 'v) list -> Map<'k,'v list> when 'k: comparison

/// 将键值对列表转化为二级JaggedMap，键可能重复的，相同键的值收集到列表中。
val toJaggedMap:
  triples: ('x * 'y * 'z) list -> Map<'x,Map<'y,'z list>>
    when 'x: comparison and 'y: comparison

/// 取列表的最后一个元素（以单元素列表返回），空列表报错
val takeLast: ls: 'a list -> 'a list

/// 将键值对列表转化为二级JaggedMap，相同键的值后来者赢。
val toUniqueJaggedMap:
  triples: ('x * 'y * 'z) list -> Map<'x,Map<'y,'z>>
    when 'x: comparison and 'y: comparison

/// 从二级JaggedMap构造列表，生成三元组的列表
val ofJaggedMap:
  mp: Map<'u,Map<'v,'w>> -> ('u * 'v * 'w) list
    when 'u: comparison and 'v: comparison

/// 列表开始的n个元素逆序放入第一个列表，第二个列表为剩余列表。
val advance: n: int -> ls: 't list -> 't list * 't list

/// 列表开始的元素满足条件，逆序放入第一个列表，第二个列表为剩余列表。
val advanceWhile: predicate: ('t -> bool) -> ls: 't list -> 't list * 't list

///左右括号平衡:根据右括号找配对的左括号
val findBalanceLeft:
  left: 'a -> right: 'a -> ls: 'a list -> int when 'a: equality

///返回符号的深度优先顺序列表。
val depthFirstSort:
  nodes: Map<'t,'t list> -> start: 't -> 't list when 't: comparison

/// 计算长度，并返回反向列表
val countRev: ls: 'a list -> int * 'a list

///分割字符串如：abcbcde会被c分解成[ab][c][b][c][de]
val splitBy: symbol: 'a -> prodBody: 'a list -> 'a list list when 'a: equality

/// 叉幂
val crosspower: n: int -> ls: 'a list -> 'a list list

/// 字符列表转字符串
val toString: chars: char list -> System.String

/// 把源列表的元素依次前插到目标列表，结果是源列表逆序接目标列表
val move: src: 'a list -> tgt: 'a list -> 'a list

/// 判断列表是否以指定序列开头
val isPrefix: prefix: 'a list -> lst: 'a list -> bool when 'a: equality

/// 判断列表是否以指定序列结尾
val isSuffix: suffix: 'a list -> lst: 'a list -> bool when 'a: equality

/// 取列表前面所有断言为真的项，加上第一个断言为假的项（如果有）
[<System.Obsolete ("=>advanceWhile")>]
val takeUntilNot: predicate: ('t -> bool) -> ls: 't list -> 't list
