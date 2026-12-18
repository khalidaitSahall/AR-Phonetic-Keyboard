# ============================================================
# تشغيل لوحة المفاتيح العربية الصوتية
# هاد الملف غير كيقرا Remap.cs وكيشغلو
# خاص الملفات يكونو كاملين في نفس المجلد:
# Remap.cs + AR_Phonetic.ps1 + Shaghel.bat
# ============================================================

# قراءة كود C# من ملف Remap.cs
# $PSScriptRoot يعني المجلد لي فيه هاد الملف
# System.Windows.Forms خاصنا باش نراقبو الكلافيي
Add-Type -Path "$PSScriptRoot\Remap.cs" -ReferencedAssemblies System.Windows.Forms

# رسالة كتبان ملي يبدا السكريبت
# Win+Space AR  = كتابة عربية بالدارجة
# Win+Space FRA = كلافيي فرنسي عادي
# ESC           = توقيف السكريبت
Write-Host "Khdam: Win+Space AR = phonetic, FRA = 3adi, ESC = wa99ef"

# تشغيل المراقبة ديال الكلافيي
# البرنامج غادي يبقى خدام هنا حتى تضغط ESC
[Remap]::Run()

# هاد الرسالة كتبان غير ملي توقف بـ ESC
Write-Host "Wa9ef b ESC"
