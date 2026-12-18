@echo off
rem ============================================================
rem تشغيل لوحة المفاتيح العربية الصوتية
rem هاد الملف هو لي كتضغط عليه جوج مرات باش يبدا كلشي
rem خاصو يكون في نفس المجلد مع Remap.cs و AR_Phonetic.ps1
rem ============================================================

rem عنوان النافذة لي غادي تبان
title AR Phonetic

rem تشغيل PowerShell وقراءة ملف AR_Phonetic.ps1
rem -NoProfile          = بلا إعدادات خاصة
rem -ExecutionPolicy Bypass = خليه يخدم بلا ما يطلب إذن
rem %~dp0               = المجلد لي فيه هاد الملف
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0AR_Phonetic.ps1"

rem ملي توقف بـ ESC، النافذة تبقى محلولة
rem باش تشوف واش كان شي خطأ، واضغط أي مفتاح باش تسدها
pause
