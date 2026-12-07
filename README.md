# No Max Bills: Redux - 1.7 Fix (Continued)

Removes RimWorld's limit of fifteen bills per workbench.

This continued edition provides a native RimWorld 1.7 build and fixes the startup Harmony error reported by users of the original Workshop release. The optional Better Workbench Management / ImprovedWorkbenches compatibility patch is now applied only when its target type and `GetMaxBills` method actually exist, so running without that mod no longer produces an `Undefined target method` exception.

Hemogen extraction is allowed while Blood Loss severity is below `0.55`. Each extraction still adds `0.45` severity, so repeated extraction or ongoing bleeding can remain dangerous.

## Requirements

- RimWorld 1.7
- [Harmony](https://steamcommunity.com/sharedfiles/filedetails/?id=2009463077)

Enable only one No Max Bills edition at a time.

## 中文说明

移除 RimWorld 工作台最多只能设置 15 条账单的限制。

本续作版提供原生 RimWorld 1.7 构建，并修复原 Workshop 版本评论中报告的 Harmony 启动报错。现在只有在检测到 Better Workbench Management / ImprovedWorkbenches 的目标类型和 `GetMaxBills` 方法时才会应用兼容补丁；未安装该模组时不再产生 `Undefined target method` 异常。

失血严重度低于 `0.55` 时允许提取血原质。每次提取仍会增加 `0.45` 失血严重度，因此连续提取或持续出血仍可能造成危险。

需要 RimWorld 1.7 和 Harmony。请勿与原版或其他 No Max Bills 版本同时启用。

## Attribution

- Based on [No Max Bills: Redux](https://github.com/just-harry/no-max-bills-redux-for-rimworld) by Just Harry.
- That project recreates KiameV's [No Max Bills](https://steamcommunity.com/sharedfiles/filedetails/?id=1588831229).
- Original Workshop release: [No Max Bills: Redux](https://steamcommunity.com/sharedfiles/filedetails/?id=3526216885).

The original 0BSD license is preserved in [LICENSE](LICENSE).
