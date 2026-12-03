[<RequireQualifiedAccess>]
module FSharp.Idioms.Graph

///输入任意的集合列表sets，
///如果集合列表的任意二个集合有相同的元素，就将其合并。
///最后返回的集合列表，没有任意的两个集合是有共同元素的。
val disjoint: sets: Set<Set<'a>> -> Set<Set<'a>> when 'a: comparison

///根据pairs提供的推理关系，从右侧开始计算，不断用右側的子集（已知）填充左側的超集(FST)
val propagate:
  result: Map<'a,Set<'a>> -> pairs: Set<'a * 'a> -> Map<'a,Set<'a>>
    when 'a: comparison

/// 收集图中所有顶点
val getVertices: graph: ('c * 'c) seq -> Set<'c> when 'c: comparison

/// 拓扑排序，返回顶点的线性序列
val topologicalSort: graph: ('a * 'a) list -> 'a list when 'a: comparison
