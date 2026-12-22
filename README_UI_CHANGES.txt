PREMIER ERP HR  -  NEW UI + ICON/ALIGNMENT PASS
================================================
Base: original Premier_ERP_HR SOURCE project (code-behind .cs kept; NOT precompiled).

1. New UI applied
   - MasterPage.master  : new header/sidebar/footer from the NewUI build (CodeFile form restored)
   - Default.aspx       : new login page (same control IDs/handlers as Default.aspx.cs)
   - assets/css/premier-theme.css : global theme (now v2, cache-busted in the master)
   - Restored the "Deduction Master" menu item that the NewUI build had dropped.

2. Action icons (Edit / Delete / Approve / Decline / View / Print / Download)
   Cause of the missing icons: pages use <asp:LinkButton class="btn btn-sm fa fa-pencil">; the new
   theme forced Poppins on every .btn, which stripped the Font Awesome glyph (empty boxes).
   - premier-theme.css section 14 = one icon-button system, same size (34px), colour by action,
     hover states, xs size, works inside modals, also styles the existing .act-btn pages.
   - Approve/Reject/Decline/Edit/Modify/Delete TEXT buttons now carry a matching icon.
   - 245 icon buttons got tooltips (Edit / Delete / Approve / Decline / Print / Download / View).
   - 5 decline buttons that used an "info" or "trash" icon now use the Decline (x) icon.
   - 2 icon buttons that also had visible text "Edit" are icon-only now.
   - 20 "Reject" buttons were green (btn-success) -> now red (btn-danger).
   - MasterPage.master: small script keeps action cells on one line, centred.

3. Alignment fixes
   - HR_Manual_Entry/Empoyee_ManualAttendance.aspx : CssClass "form control" -> "form-control".
   - Annual_Appraisal_Form/*Sub_Approval1/2, *Labour_sub : rating boxes styled (form-control, 70px).

NOT included (same as the NewUI package): assets/uploads (user files), Bin/Debug.zip, .vs
-> copy assets/uploads from your live/previous folder before deploying.
No C# code-behind was modified.
