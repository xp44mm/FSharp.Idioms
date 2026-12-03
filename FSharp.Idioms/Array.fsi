[<RequireQualifiedAccess>]
module FSharp.Idioms.Array

/// 对每个元素执行副作用，原样返回原数组
val tap: f: ('a -> unit) -> source: 'a array -> 'a array

/// 带索引对每个元素执行副作用，原样返回原数组
val tapi: f: (int -> 'a -> unit) -> source: 'a array -> 'a array

/// 数组逆序转成列表
val toRevList: source: 'a array -> 'a list

/// 将键值对数组转化为Map，键可能重复的，相同键的值收集到数组中。
val toMap: pairs: ('k * 'v) array -> Map<'k,'v array> when 'k: comparison

/// 将键值对数组转化为二级JaggedMap，键可能重复的，相同键的值收集到数组中。
val toJaggedMap:
  triples: ('x * 'y * 'z) array -> Map<'x,Map<'y,'z array>>
    when 'x: comparison and 'y: comparison

/// 将键值对数组转化为二级JaggedMap，相同键的值后来者赢。
val toUniqueJaggedMap:
  triples: ('x * 'y * 'z) array -> Map<'x,Map<'y,'z>>
    when 'x: comparison and 'y: comparison

/// 从二级JaggedMap构造数组，生成三元组的数组
val ofJaggedMap:
  mp: Map<'u,Map<'v,'w>> -> ('u * 'v * 'w) array
    when 'u: comparison and 'v: comparison

/// 把所有行的列数对齐到最大,value是填充值
val alignCols: value: 'a -> cells: 'a array array -> 'a array array

/// 创建 rows 行 cols 列的锯齿数组，元素为类型的默认值
val createJaggedArray: rows: int -> cols: int -> 'a array array

/// 根据给定的索引列表分割数组
/// indices: 分割点的索引列表（每个索引是各个部分的起始位置）
/// array: 要分割的数组
/// 返回：每个部分的 (起始索引, 结束索引, 子数组)
val splitByIndex:
  indices: int array -> array: 'T array -> (int * int * 'T array) array
