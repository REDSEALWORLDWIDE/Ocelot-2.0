# Minecraft Xbox 360 Edition TU75 profile
# This rebuild is profile-based so you do not hardcode TU29 logic into the EXE.
name=Minecraft Xbox 360 Edition
titleUpdate=TU75
gameTitle=Minecraft Xbox 360 Edition
titleId=
executableName=default.xex
notes=TU75 profile. Fill in verified TU75 offsets below. Do not reuse TU29 offsets unless you have confirmed they are unchanged.
# Example format:
# offset.PlayerHealth=0x00000000|float|Replace with verified TU75 address
# offset.InventoryBase=0x00000000|bytes|Replace with verified TU75 address


# ---------------------------------------------------------------------
# Offline preset placeholder keys. Replace 0x00000000 with verified TU75
# addresses from your own legal offline testing environment before enabling
# any disabled preset templates. Leaving these at zero will not be useful.
# ---------------------------------------------------------------------
offset.PlayerMoveSpeed=0x00000000|float|Placeholder movement speed address; replace before use
offset.PlayerJumpVelocity=0x00000000|float|Placeholder jump velocity address; replace before use
offset.PlayerGravityScale=0x00000000|float|Placeholder gravity scale address; replace before use
offset.PlayerVerticalVelocity=0x00000000|float|Placeholder vertical velocity address; replace before use
offset.FallDamageEnabled=0x00000000|byte|Placeholder fall damage flag address; replace before use
offset.WorldTimeOfDay=0x00000000|float|Placeholder world time address; replace before use

# Requested offline template keys - placeholders only.
# Replace zeros with verified TU75 addresses from your own legal/offline testing before enabling templates.
offset.PlayerJumpHeight=0x00000000|float|Placeholder jump height address; replace before use
offset.RenderDebugFlag=0x00000000|byte|Placeholder render/debug flag address; replace before use
offset.CombatRangeDebug=0x00000000|float|Placeholder offline combat-range/debug value; replace before use
