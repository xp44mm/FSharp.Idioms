module FSharp.Idioms.EqualityComparers.EqualityComparerUtils

/// 结构相等且类型声明了 SetEquals 时，用集合语义比较
val SetEqualsEquatableEq: ty: System.Type -> ('a -> obj * obj -> bool) option

/// IStructuralEquatable 的相等比较器
val IStructuralEquatableEq: ty: System.Type -> ('a -> obj * obj -> bool) option

/// 默认的相等比较器列表，按顺序尝试
val equalities: (#System.Type -> ('b -> obj * obj -> bool) option) list

/// 由比较器列表组合出相等判断函数
val equalFn:
  equalities: (System.Type ->
                 (System.Collections.IEqualityComparer -> obj * obj -> bool) option) list ->
    ('a * 'b -> bool)

/// 两个 obj 的相等判断
val equalObj: (obj * obj -> bool)

/// 两个同类型值的相等判断
val equal: x: 't * y: 't -> bool
