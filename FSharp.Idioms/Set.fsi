[<RequireQualifiedAccess>]
module FSharp.Idioms.Set

/// HashSet 转 Set
val ofHashSet:
  hset: System.Collections.Generic.HashSet<'t> -> Set<'t> when 't: comparison

/// Set 转 HashSet
val toHashSet:
  set: Set<'t> -> System.Collections.Generic.HashSet<'t> when 't: comparison

/// 按投影分组，返回 (组键, 组内元素集合) 的集合
val groupBy:
  projection: ('t -> 'a) -> st: Set<'t> -> Set<'a * Set<'t>>
    when 't: comparison and 'a: comparison

/// 對相同鍵的值集合進行並集操作
val unionByKey:
  entries: #seq<'k * Set<'v>> -> Set<'k * Set<'v>>
    when 'k: comparison and 'v: comparison

/// 将键值对数组转化为Map，键可能重复的，相同键的值收集到Set中。
val toMap:
  pairs: Set<'k * 'v> -> Map<'k,Set<'v>> when 'k: comparison and 'v: comparison

/// 从二级JaggedMap构造三元组集合
val ofJaggedMap:
  mp: Map<'a,Map<'b,'c>> -> Set<'a * 'b * 'c>
    when 'a: comparison and 'b: comparison and 'c: comparison

/// 将键值对数组转化为二级JaggedMap，键可能重复的，相同键的值收集到Set中。
val toJaggedMap:
  triples: Set<'x * 'y * 'z> -> Map<'x,Map<'y,Set<'z>>>
    when 'x: comparison and 'y: comparison and 'z: comparison

/// 将键值对数组转化为二级JaggedMap，相同键的值后来者赢。
val toUniqueJaggedMap:
  triples: Set<'x * 'y * 'z> -> Map<'x,Map<'y,'z>>
    when 'x: comparison and 'y: comparison and 'z: comparison

/// 返回元素在集合中的序号（按升序排列的位置）
val getIndex: e: 'a -> st: Set<'a> -> int when 'a: comparison

/// 两个集合的笛卡尔积
val allPairs:
  st1: Set<'T1> -> st2: Set<'T2> -> Set<'T1 * 'T2>
    when 'T1: comparison and 'T2: comparison

///集合中任意两个元素的组合
val combine2: st: Set<'a> -> Set<'a * 'a> when 'a: comparison

/// 叉幂
val crosspower: n: int -> st: Set<'a> -> Set<'a list> when 'a: comparison

///返回符号的深度优先顺序列表。
val depthFirstSort:
  nodes: Map<'t,Set<'t>> -> start: 't -> 't list when 't: comparison
