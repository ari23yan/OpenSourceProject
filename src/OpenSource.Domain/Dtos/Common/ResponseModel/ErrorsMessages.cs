using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenSource.Domain.Dtos.Common.ResponseModel
{
    public class ErrorsMessages
    {
        public static string FaildLogin = "خطا، لطفا دوباره تلاش کنید";
        public static string SuccessLogin = "ورود موفقیت‌آمیز";
        public static string UserORPasswrodIsWrong = "نام کاربری یا رمز عبور اشتباه است";
        public static string NotAuthenticated = "کاربر تأیید نشده است";
        public static string Authenticated = "کاربر تأیید شده است";
        public static string NotFound = "یافت نشد";
        public static string SuccessRegister = "ثبت‌نام با موفقیت انجام شد";
        public static string UserNotfound = "کاربر یافت نشد، لطفا دوباره تلاش کنید";
        public static string NotActive = "حساب کاربری غیرفعال است";
        public static string PassswordAndConfrimPassswordIsnotEqueal = "رمز عبور و تأیید آن یکسان نیستند، لطفا دوباره تلاش کنید";
        public static string UserExist = "یک کاربر با این مشخصات قبلا وجود دارد";
        public static string Exist = "رکوردی با این مشخصات قبلا وجود دارد";
        public static string NullInputs = "مقادیر ورودی را به صورت صحیح وارد نمایید";
        public static string SuccessfullOperation = "عملیات با موفقیت انجام شد";
        public static string FaildOperation = "عملیات ناموفق بود";
        public static string TokenErrror = "توکن یافت  نشد / منقظی شده است";
        public static string OtpIncorrect = "کد OTP اشتباه است";
        public static string OtpSended = "کد تأیید برای شما ارسال شد.";
        public static string UnexpiredOtpAlreadyExists = "یک کد به تازگی برای این شماره ارسال شده است، کمی بعد تلاش کنید";
        public static string PermissionDenied = "دسترسی امکان‌پذیر نیست";
        public static string InternalServerError = "خطای داخلی سرور";
        public static string PhoneNumberAlreadyExist = "شماره تلفن در پایگاه داده وجود دارد";
        public static string UsernameAlreadyExist = "نام کاربری در پایگاه داده وجود دارد";
        public static string SmsPanelNotResponding = "ارسال پیامک ممکن نیست، خطای داخلی سرور فراپیامک";
        public static string MenusIsNotValid = "خطا،انتخاب منو برای نقش الزامیست";
        public static string PermissionIsNotValid = "خطا،انتخاب دسترسی برای نقش الزامیست";
        public static string DuplicateDepartmentError = "اطلاعات بخش وارد شده تکراریست";
        public static string MasterDepartmentNotFoundError = "دپارتمان مورد نظر یافت نشد";
        public static string SubDepartmentNotFoundError = "واحد مورد نظر یافت نشد";
        public static string DuplicateSectionError = "قسمتی با این نام موجود میباشد";

        public static string GalleryNotFoundError = "گالری  مورد نظر یافت نشد";


    }
}
