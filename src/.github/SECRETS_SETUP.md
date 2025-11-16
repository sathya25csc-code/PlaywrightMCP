# GitHub Actions Secrets Setup Guide

## 🔐 Setting Up Repository Secrets for CI/CD

This guide walks through adding the required secrets to your GitHub repository so that GitHub Actions workflows can authenticate with DemandStream during automated test runs.

---

## Step 1: Navigate to Repository Settings

1. Go to your GitHub repository
2. Click **Settings** (top menu bar)
3. Click **Secrets and variables** (left sidebar)
4. Click **Actions** (submenu)

You should now be on the **Repository secrets** page.

---

## Step 2: Add MCP_USERNAME Secret

1. Click **New repository secret** button
2. Fill in the form:
   - **Name:** `MCP_USERNAME`
   - **Secret:** `your-test-username@demandstream.com`
3. Click **Add secret**

---

## Step 3: Add MCP_PASSWORD Secret

1. Click **New repository secret** button again
2. Fill in the form:
   - **Name:** `MCP_PASSWORD`
   - **Secret:** `your-test-password`
3. Click **Add secret**

---

## Step 4: Verify Secrets Are Set

You should now see two secrets in the list:

```
MCP_PASSWORD    Updated just now
MCP_USERNAME    Updated just now
```

✅ If both are showing, your secrets are correctly configured.

---

## Step 5: Test the Workflow

1. Make a small commit to your repository:
   ```bash
   git add .
   git commit -m "Test CI/CD workflow"
   git push origin main
   ```

2. Go to **Actions** tab in GitHub
3. Watch the **Automation Tests CI/CD** workflow run
4. Check the logs to verify secrets are being passed correctly

Expected output:
```
Run dotnet test --configuration Release --no-build --logger "trx;LogFileName=TestResults.trx" --results-directory ./TestResults --verbosity normal
  env:
    MCP_USERNAME: ***
    MCP_PASSWORD: ***
```

Note: Secrets are masked as `***` in logs for security.

---

## 🔒 Best Practices

### ✅ DO:

- ✅ Use environment variables in CI/CD (GitHub Secrets)
- ✅ Use user-secrets for local development
- ✅ Rotate credentials regularly
- ✅ Use separate credentials for CI/CD (not your personal account)
- ✅ Keep secrets in GitHub Secrets, never in code or `.feature` files

### ❌ DON'T:

- ❌ Hardcode credentials in feature files
- ❌ Put secrets in `testdata.json`
- ❌ Commit `appsettings.json` with real credentials
- ❌ Share secret values in commits or logs
- ❌ Use production credentials for testing

---

## 🔄 Updating Secrets

To update a secret:

1. Go to **Settings → Secrets and variables → Actions**
2. Click the pencil icon ✏️ next to the secret
3. Update the value
4. Click **Update secret**

The change takes effect on the next workflow run.

---

## 🗑️ Removing Secrets

To remove a secret:

1. Go to **Settings → Secrets and variables → Actions**
2. Click the trash icon 🗑️ next to the secret
3. Confirm deletion

---

## 🐛 Troubleshooting

### Issue: Workflow still fails with "Credentials not found"

**Solution:**
1. Verify secrets are added (should see both in list)
2. Check workflow file uses `${{ secrets.MCP_USERNAME }}` syntax
3. Re-run the workflow after adding/updating secrets
4. Check logs for typos in environment variable names

### Issue: Can't see the "Actions" submenu in Secrets

**Solution:**
1. Go to **Settings → Secrets and variables** (you should see the submenu)
2. Click **Actions** tab at the top

### Issue: Workflow runs but secrets are empty

**Solution:**
1. Verify you're in **Repository secrets**, not **Environment secrets**
2. Check the workflow file references `secrets.*` correctly:
   ```yaml
   env:
     MCP_USERNAME: ${{ secrets.MCP_USERNAME }}
     MCP_PASSWORD: ${{ secrets.MCP_PASSWORD }}
   ```

---

## 📋 Verification Checklist

- [ ] Both `MCP_USERNAME` and `MCP_PASSWORD` secrets are added
- [ ] Secrets show in GitHub UI (Settings → Secrets → Actions)
- [ ] Workflow file references secrets correctly
- [ ] Workflow has run at least once
- [ ] Test run shows "***" for secret values in logs (masked)
- [ ] Tests pass with credentials from secrets

---

## 🔗 Related Documentation

- **README.md** – Main documentation
- **SETUP.md** – Local development setup (user-secrets)
- **automation-tests.yml** – GitHub Actions workflow file

---

## 📬 Need Help?

If secrets aren't working:

1. Check the workflow logs in GitHub Actions
2. Verify the secret names are spelled correctly
3. Re-run the workflow after updating secrets
4. Contact your team lead or see the troubleshooting section above

---

**Last Updated:** November 2025
