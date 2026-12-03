module FSharp.Idioms.Literals.ValuePrinterApp

/// 默认的值打印器列表，按顺序尝试
val printers:
  (#System.Type ->
     (FSharp.Idioms.Literals.ValuePrinters.Loop -> obj -> int -> string) option) list

/// 根据优先级确定表达式是否带括号
val valueStringify:
  printers: (System.Type ->
               (FSharp.Idioms.Literals.ValuePrinters.Loop ->
                  obj -> int -> string) option) list ->
    ty: System.Type -> (obj -> int -> string)
