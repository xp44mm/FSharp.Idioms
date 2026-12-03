module FSharp.Idioms.Zeros.ZeroUtils

/// 默认的零值生成器列表，按顺序尝试
val tries:
  (#System.Type -> (FSharp.Idioms.Zeros.TryZeros.Loop -> objnull) option) list

/// 主函数
val getZero:
  tries: (System.Type -> (FSharp.Idioms.Zeros.TryZeros.Loop -> obj) option) list ->
    ty: System.Type -> obj
