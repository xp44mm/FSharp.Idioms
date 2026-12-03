module FSharp.Idioms.Eulerian

type Vector =
    {
      startPoint: int * int
      endPoint: int * int
      penUp: bool
    }

    /// 由起点、终点、是否抬笔构造向量
    static member
      just: startp: (int * int) * endp: (int * int) * penUp: bool -> Vector

    /// 反向向量：起点终点互换
    member rev: unit -> Vector

and Line =
    {
      points: Set<int * int>
      penUp: bool
    }

    /// 由点集与抬笔标记构造线条
    static member create: points: Set<int * int> * penUp: bool -> Line

    /// 线条拆成向量列表
    member toVectors: unit -> Vector list

/// 线条列表转成集合（去重）
val getLineSet: lines: Line list -> Set<Line>

/// 从指定点出发，取出下一个未使用的向量及其剩余向量集合
val forwardNextVector:
  vectors: Set<Vector> -> int * int -> (Vector * Set<Vector>) option

/// 单一线条的一笔连
val simpleSort:
  sortedVectors: Vector list ->
    restVectors: Set<Vector> -> Vector list * Set<Vector>

/// 把环插入到已有路径中，形成一笔连
val insertRing:
  skip: Vector list ->
    basePath: Vector list -> restVectors: Set<Vector> -> Vector list

/// 考虑环的一笔连
val sortVectors: lines: Line list -> Vector list
