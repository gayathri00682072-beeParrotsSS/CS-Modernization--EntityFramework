# 📧 Azure Communication Services Email Setup Guide

## What I've Implemented

✅ **Azure.Communication.Email** NuGet package installed  
✅ **EmailService** class created with Azure integration  
✅ **InviteMemberAsync** updated to send actual emails  
✅ **Beautiful HTML email templates** for invitations  
✅ **Fallback logging** when email is disabled (current mode)  

---

## Current Status: EMAIL SERVICE DISABLED

The email service is currently **DISABLED** in `appsettings.json`:
```json
"AzureCommunicationServices": {
  "Enabled": false
}
```

**What happens now when you send an invitation:**
- ✅ API call works successfully
- ✅ Invitation link is generated
- ⚠️ Email is NOT sent
- ℹ️ Invitation link is **logged to console** like this:

```
╔════════════════════════════════════════════════════════════════
║ 📧 INVITATION EMAIL (Email Service Disabled)
╠════════════════════════════════════════════════════════════════
║ To: friend@example.com
║ Board: Chennai Super Kings
║ Invited By: Demo User
║ Message: Join our cricket board!
╠════════════════════════════════════════════════════════════════
║ 🔗 Invitation Link:
║ http://localhost:5174/invitations/{token}
╚════════════════════════════════════════════════════════════════
```

You can copy this link to test the invitation flow manually!

---

## How to Enable Azure Communication Services Email

### Step 1: Create Azure Account
1. Go to [Azure Portal](https://portal.azure.com)
2. Sign up for free trial (includes $200 credit for 30 days)
3. Or use existing Azure subscription

### Step 2: Create Communication Services Resource
1. In Azure Portal, click **"Create a resource"**
2. Search for **"Communication Services"**
3. Click **"Create"**
4. Fill in:
   - **Subscription**: Your subscription
   - **Resource Group**: Create new or use existing
   - **Resource Name**: `cricketsocial-comms` (or your choice)
   - **Data Location**: Choose nearest region (e.g., United States)
5. Click **"Review + Create"** → **"Create"**
6. Wait for deployment (~1-2 minutes)

### Step 3: Get Connection String
1. Go to your Communication Services resource
2. Click **"Keys"** in left sidebar
3. Copy **"Connection string"** (Primary or Secondary)
4. It looks like: `endpoint=https://xxxxx.communication.azure.com/;accesskey=xxxxxx`

### Step 4: Set Up Email Domain
1. In Azure Portal, search for **"Email Communication Services"**
2. Click **"Create"**
3. Fill in:
   - **Subscription**: Same as above
   - **Resource Group**: Same as above
   - **Email Service Name**: `cricketsocial-email`
   - **Region**: Same as Communication Services
4. Click **"Review + Create"** → **"Create"**
5. Once created, go to the resource
6. Click **"Provision Domains"** → **"Add domain"**

**Option A: Free Subdomain (Quick Start - Recommended for Testing)**
1. Select **"Azure subdomain"**
2. Choose a unique subdomain name (e.g., `cricketsocial-notify`)
3. You'll get: `DoNotReply@{your-subdomain}.azurecomm.net`
4. Click **"Add"** - Instant setup, no verification needed!

**Option B: Custom Domain (Production - Requires DNS)**
1. Select **"Custom domain"**
2. Enter your domain (e.g., `notific ations.cricketsocial.com`)
3. Add DNS TXT records to verify ownership (provided by Azure)
4. Wait for verification (~10-60 minutes)

### Step 5: Connect Email to Communication Services
1. Go back to your **Communication Services** resource
2. Click **"Email"** → **"Connect"** → **"Try Email"**
3. Select your Email Communication Services resource
4. Click **"Connect"**

### Step 6: Configure appsettings.json
Open [appsettings.json](cci:1://file:///d:/CS-Modernization-main/Copilotbackend/CricketSocial.API/appsettings.json:0:0-50:0) and update:

```json
"AzureCommunicationServices": {
  "ConnectionString": "endpoint=https://YOUR_RESOURCE.communication.azure.com/;accesskey=YOUR_KEY",
  "SenderEmail": "DoNotReply@YOUR_SUBDOMAIN.azurecomm.net",
  "Enabled": true
},
"FrontendUrl": "http://localhost:5174"
```

**Example with Azure subdomain:**
```json
"AzureCommunicationServices": {
  "ConnectionString": "endpoint=https://cricketsocial-comms.communication.azure.com/;accesskey=abcd1234xyz...",
  "SenderEmail": "DoNotReply@cricketsocial-notify.azurecomm.net",
  "Enabled": true
}
```

### Step 7: Restart Backend
```powershell
# Stop current backend (if running)
Stop-Process -Name "CricketSocial.API" -ErrorAction SilentlyContinue

# Start with new config
cd D:\CS-Modernization-main\Copilotbackend
dotnet run --project .\CricketSocial.API\CricketSocial.API.csproj
```

### Step 8: Test!
1. Login to frontend: `http://localhost:5174`
2. Go to any board you own
3. Click **"Invite"** tab
4. Enter a real email address
5. Click **"Send Invitation"**
6. Check console - should see: `✅ Invitation email sent to {email}`
7. **Check your inbox!** 📬

---

## Email Template Preview

The invitation email includes:
- 🎨 Beautiful gradient header
- 📝 Board name and inviter details
- 💬 Optional custom message
- 🔘 Big "Accept Invitation" button
- 🔗 Plaintext link as fallback
- ⏰ 7-day expiry notice
- 📱 Mobile-responsive HTML

---

## Pricing (Azure Communication Services Email)

### Free Trial
- $200 credit for 30 days
- More than enough for testing

### After Trial (Pay-as-you-go)
- **First 2,500 emails/month**: FREE
- **2,501 - 100,000**: $0.45 per 1,000 emails
- **100,001+**: $0.40 per 1,000 emails

**Example:** 10,000 invitation emails/month = ~$3.38/month

---

## Troubleshooting

### "Email not sent - service disabled"
✅ This is normal! Email service is disabled by default.  
→ Follow steps above to enable Azure Communication Services

### "Failed to send email: Unauthorized"
❌ Connection string is incorrect  
→ Copy fresh connection string from Azure Portal → Keys

### "Failed to send email: Sender not verified"
❌ Email domain not properly connected  
→ Go to Communication Services → Email → Verify connection

### "Email sent but not received"
1. Check spam/junk folder
2. Verify sender email matches Azure domain exactly
3. Check Azure Portal → Email logs for delivery status
4. Try with different recipient email (Gmail, Outlook, etc.)

### Want to test without Azure?
The current setup already works! Just check the backend console for invitation links after sending them. You can manually copy these links to test the invitation flow.

---

## Summary

**Current State:**
- ✅ Email service code is fully implemented
- ✅ Beautiful HTML email templates ready
- ⚠️ Email sending disabled (logs links to console instead)
- ✅ Backend builds and runs successfully

**To Enable Email:**
1. Create Azure Communication Services (5 min)
2. Set up free Azure subdomain (instant)
3. Update appsettings.json with connection string
4. Set `Enabled: true`
5. Restart backend
6. Test! 🎉

**Cost:**
- Free trial: $200 credit (30 days)
- After: $0.45 per 1,000 emails (first 2,500 free monthly)

---

**Files Modified:**
- ✅ [CricketSocial.API.csproj](cci:1://file:///d:/CS-Modernization-main/Copilotbackend/CricketSocial.API/CricketSocial.API.csproj:0:0-10:0) - Added Azure.Communication.Email package
- ✅ [appsettings.json](cci:1://file:///d:/CS-Modernization-main/Copilotbackend/CricketSocial.API/appsettings.json:0:0-50:0) - Added Azure config section
- ✅ [IEmailService.cs](cci:1://file:///d:/CS-Modernization-main/Copilotbackend/CricketSocial.API/Services/Interfaces/IEmailService.cs:0:0-10:0) - Interface (NEW)
- ✅ [EmailService.cs](cci:1://file:///d:/CS-Modernization-main/Copilotbackend/CricketSocial.API/Services/Implementations/EmailService.cs:0:0-10:0) - Implementation (NEW)
- ✅ [Program.cs](cci:1://file:///d:/CS-Modernization-main/Copilotbackend/CricketSocial.API/Program.cs:50:0-100:0) - Registered EmailService
- ✅ [Services.cs](cci:1://file:///d:/CS-Modernization-main/Copilotbackend/CricketSocial.API/Services/Implementations/Services.cs:650:0-700:0) - Updated InviteMemberAsync

**Ready to go!** 🚀
