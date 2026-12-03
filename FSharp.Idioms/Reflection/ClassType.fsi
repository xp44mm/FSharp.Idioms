module FSharp.Idioms.Reflection.ClassType

/// <summary>
/// Gets the mmbr's value on the object.
/// </summary>
/// <param name="mmbr">The mmbr.</param>
/// <param name="target">The target object.</param>
/// <returns>The mmbr's value on the object.</returns>
val ReadMemberValue: mmbr: System.Reflection.MemberInfo -> target: obj -> obj

/// <summary>
/// Sets the mmbr's value on the target object.
/// </summary>
/// <param name="mmbr">The mmbr.</param>
/// <param name="target">The target.</param>
/// <param name="value">The value.</param>
val WriteMemberValue:
  mmbr: System.Reflection.MemberInfo -> target: obj -> value: obj -> unit

/// <summary>
/// Determines whether the specified MemberInfo can be read.
/// </summary>
/// <param name="mmbr">The MemberInfo to determine whether can be read.</param>
/// <returns>
/// 	<c>true</c> if the specified MemberInfo can be read; otherwise, <c>false</c>.
/// </returns>
val CanReadMemberValue: mmbr: System.Reflection.MemberInfo -> bool

/// <summary>
/// Determines whether the specified MemberInfo can be set.
/// </summary>
/// <param name="mmbr">The MemberInfo to determine whether can be set.</param>
/// <returns>
/// 	<c>true</c> if the specified MemberInfo can be set; otherwise, <c>false</c>.
/// </returns>
val CanWriteMemberValue: mmbr: System.Reflection.MemberInfo -> bool
