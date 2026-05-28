Ocelot Xbox Notification Patch
==============================

Added a main-window option:

  [x] Xbox notifications ON

When enabled, Ocelot tries to send a dashboard/XNotify-style notification when:

- the app connects to the console,
- a raw command is sent,
- a preset starts,
- a preset finishes.

Notes:

- Mock / No Console mode logs the notification instead of sending it.
- Live console notifications depend on your XBDM/JRPC/RPC plugin supporting a notify/xnotify command.
- If the plugin does not accept the notification command, the app logs the failed response but keeps working.
- You can turn the option off any time from the main GUI.
