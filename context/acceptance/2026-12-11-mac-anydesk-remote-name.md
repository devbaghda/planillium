# Acceptance — Mac: record the AnyDesk remote PC's name (2026-12-11)

**User's words:** "can we also keep record of the anydesk window title?" Diary showed just "AnyDesk"; wants the
remote PC's name. Chosen: option 1 (read the name from AnyDesk's Address Book window, remember it, fall back to the ID).

**Finding (read-only, live AnyDesk):** the session window and its tab are titled with the remote AnyDesk ID only
("1 234 567 890"). Names (e.g. "Office PC") exist only in the Address Book window's list (row: name + ID);
`~/.anydesk/user.conf` holds IDs with empty name fields.

- B1 Session window titled with an ID that has a known name: the diary title is "<name> - AnyDesk".
- B2 ID not in the Address Book (or never read): the diary title is "<ID as shown> - AnyDesk", no crash.
- B3 Address Book window closed or absent: names remembered from earlier reads still apply.
- B4 Names are remembered in `anydesk-names.json` in the data folder (never the repo); a corrupt or missing file
  gives an empty memory, no crash.
- B5 The Address Book is re-read at most once per 5 minutes; once per minute while an ID is unknown.
- B6 A window not titled with an ID (e.g. "Address Book", "AnyDesk") is left as it is.
- B7 Other apps, own app, locked screen, Telegram paths unchanged.
- Standing: real data not touched; `regular/winui` unchanged; Debug build 0 errors.

## Verdict
- Build: Debug 0 errors. Scratch project (`MENTOR_ROOT` scratch folder, links the real source files) against live AnyDesk:
  Address Book read gives 12 PCs with correct names; the open session's ID resolves to its name (B1 PASS live).
- B2, B3, B5, B6 PASS (scratch logic test). B4: file written as `{"<id>":"<name>"}`; corrupt file path by inspection (catch gives empty).
- B7 by inspection: only an added branch for the AnyDesk bundle in `NativeInput.Foreground`.
- Not seen in the installed app's Diary: UNTESTABLE until installed (needs the live app, which reads real data).
