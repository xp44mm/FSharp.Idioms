[<RequireQualifiedAccess>]
module FSharp.Idioms.Map

/// 收集可能重复的键，分组的值集合类型信息丢弃，返回seq类型。如输入(string*obj)[]类型，输出将是Map<string,seq<obj>>类型。
val fromDuplicateKeys:
  pairs: #seq<'k * 'v> -> Map<'k,'v seq> when 'k: comparison

/// 值不变，修改键。
/// 返回的键有重复，值将合并进seq<'v>中。合并后的值集将至少有一个元素。
val mapKey:
  getKey: ('k -> 'v -> 'kk) -> mp: Map<'k,'v> -> Map<'kk,'v seq>
    when 'k: comparison and 'kk: comparison

/// 整个词条包括键，包括值，都需要改变。
/// 返回的键有重复，值将合并进seq<'v>中。合并后的值集将至少有一个元素。
val mapEntry:
  getEntry: ('k -> 'v -> 'kk * 'vv) -> mp: Map<'k,'v> -> Map<'kk,'vv seq>
    when 'k: comparison and 'kk: comparison

/// 同Seq.concat
/// 返回的键有重复，值将合并进seq<'v>中。合并后的值集将至少有一个元素。
val concat: mps: #seq<Map<'k,'v>> -> Map<'k,'v seq> when 'k: comparison

/// 合并两个Map，同键的值合并进 seq
val append:
  mp1: Map<'k,'v> -> mp2: Map<'k,'v> -> Map<'k,'v seq> when 'k: comparison

/// 从词典接口创建Map
val fromInterface:
  dict: System.Collections.Generic.IDictionary<'k,'v> -> Map<'k,'v>
    when 'k: comparison

/// 判断 mp1 的键是否被 mp2 的键包含
val keyIsSubset: mp1: Map<'k,'a> -> mp2: Map<'k,'b> -> bool when 'k: comparison

/// 判断 mp1 的键是否包含 mp2 的全部键
val keyIsSuperset:
  mp1: Map<'k,'a> -> mp2: Map<'k,'b> -> bool when 'k: comparison

/// 判断两个Map的键集合是否相同
val keyIsEqual: mp1: Map<'k,'a> -> mp2: Map<'k,'b> -> bool when 'k: comparison

/// 取两个Map共有的键，值为两边的值对
val intersectByKey:
  mp1: Map<'k,'a> -> mp2: Map<'k,'b> -> ('k * ('a * 'b)) list
    when 'k: comparison

/// 取只在 mp1 中出现的键值对
val differenceByKey:
  mp1: Map<'k,'a> -> mp2: Map<'k,'b> -> Map<'k,'a> when 'k: comparison

/// 交换key,value即value-key
val inverse:
  mp: Map<'k,'v> -> Map<'v,'k list> when 'k: comparison and 'v: comparison

/// 返回键在Map中的序号（按升序排列的位置）
val getIndex: k: 'k -> mp: Map<'k,'v> -> int when 'k: comparison
