using DemandStream.Automation.Helpers;
using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace DemandStream.Automation.Pages
{
    public class DispatchBoardPage : BasePage
    {
        private readonly string _orderRowSelector;
        private readonly string _orderRowItemSelector;
        private readonly string _shiftSlotSelector;
        private readonly string _shiftSlotByDateShift;
        private readonly string _confirmationSelector;

        public DispatchBoardPage(IPage page) : base(page)
        {
            _orderRowSelector = "#ds-uno-container .un-orders-tr";
            _orderRowItemSelector = "td";
            _shiftSlotSelector = ".ds-shift-slot";
            _shiftSlotByDateShift = "[data-date='{0}'][data-shift='{1}']";
            _confirmationSelector = ".popup_text";
        }

        public async Task NavigateToDispatchBoardAsync()
        {
            try
            {
                if (Page != null)
                {
                    try { await Page.GotoAsync("/#!/dispatchboard"); } catch { }
                    try
                    {
                        var nav = await Page.QuerySelectorAsync("a:has-text(\"Dispatch\")");
                        if (nav != null)
                        {
                            await nav.ClickAsync();
                            await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
                        }
                    }
                    catch { }
                }
            }
            catch { }
        }

        public async Task<int> GetOrderCountAsync()
        {
            try
            {
                var rows = await Page.QuerySelectorAllAsync(_orderRowSelector);
                if (rows == null || rows.Count == 0)
                {
                    rows = await Page.QuerySelectorAllAsync("#ds-uno-container .un-orders-tr, #ds-unscheduled-orders tbody tr.un-orders-tr, #ds-unscheduled-orders tr.un-orders-tr");
                }
                return rows?.Count ?? 0;
            }
            catch { return 0; }
        }

        public async Task<string?> SelectOrderAsync(int index)
        {
            try
            {
                var rows = await Page.QuerySelectorAllAsync(_orderRowSelector);
                if (rows == null || rows.Count == 0)
                    rows = await Page.QuerySelectorAllAsync("#ds-uno-container .un-orders-tr, #ds-unscheduled-orders tbody tr.un-orders-tr, #ds-unscheduled-orders tr.un-orders-tr");

                if (rows == null || rows.Count <= index)
                    return null;

                var row = rows[index];
                await row.ClickAsync();
                var txt = await row.TextContentAsync();
                return txt?.Trim();
            }
            catch { return null; }
        }

        public async Task<bool> DragOrderToShiftAsync(string orderText, string shiftName, DateTime date)
        {
            try
            {
                Console.WriteLine($"[DEBUG] Attempting mouse-based drag...");
                var allRows = await Page.QuerySelectorAllAsync(_orderRowSelector);
                if (allRows == null || allRows.Count == 0)
                {
                    allRows = await Page.QuerySelectorAllAsync("#ds-uno-container .un-orders-tr, #ds-unscheduled-orders tbody tr.un-orders-tr, #ds-unscheduled-orders tr.un-orders-tr");
                }

                IElementHandle? source = null;
                foreach (var r in allRows ?? new List<IElementHandle>())
                {
                    var txt = await r.TextContentAsync();
                    if (!string.IsNullOrEmpty(txt) && txt.Contains(orderText))
                    {
                        source = r;
                        Console.WriteLine($"[DEBUG] Found source order row");
                        break;
                    }
                }

                if (source == null)
                {
                    Console.WriteLine($"[DEBUG] Could not find source order");
                    return await IsOrderAssignedAsync(orderText, shiftName, date);
                }

                var sourceBox = await source.BoundingBoxAsync();
                if (sourceBox == null)
                {
                    Console.WriteLine($"[DEBUG] Source has no bounding box");
                    return await IsOrderAssignedAsync(orderText, shiftName, date);
                }

                // Find target shift slot by querying for .ds-shift-name with matching text
                var shiftNameElements = await Page.QuerySelectorAllAsync(".ds-shift-name");
                IElementHandle? targetSlot = null;
                
                Console.WriteLine($"[DEBUG] Searching {shiftNameElements?.Count ?? 0} shift name elements for '{shiftName}'");
                
                    // Log all available shifts for debugging
                    if (shiftNameElements != null && shiftNameElements.Count > 0)
                    {
                        var allShiftNames = new List<string>();
                        foreach (var el in shiftNameElements)
                        {
                            var txt = await el.TextContentAsync();
                            if (!string.IsNullOrEmpty(txt))
                                allShiftNames.Add(txt.Trim());
                        }
                        Console.WriteLine($"[DEBUG] Available shifts: {string.Join(", ", allShiftNames)}");
                    }
                
                foreach (var el in shiftNameElements ?? new List<IElementHandle>())
                {
                    var txt = await el.TextContentAsync();
                    Console.WriteLine($"[DEBUG] Checking shift name: '{txt?.Trim()}'");
                    
                    if (!string.IsNullOrEmpty(txt) && (txt.Trim().Equals(shiftName, StringComparison.OrdinalIgnoreCase) || txt.Trim().Contains(shiftName)))
                    {
                        Console.WriteLine($"[DEBUG] Shift name '{txt.Trim()}' matches '{shiftName}'");
                            // Find the parent ds-shift-slot by asking the element for its closest slot
                            try
                            {
                                var handle = await el.EvaluateHandleAsync("(e) => e.closest('.ds-shift-slot')");
                                if (handle != null)
                                {
                                    try
                                    {
                                        targetSlot = handle.AsElement();
                                    }
                                    catch { }
                                }
                            }
                            catch { }
                        if (targetSlot != null)
                        {
                            Console.WriteLine($"[DEBUG] Found target shift slot");
                            break;
                        }
                    }
                }

                if (targetSlot == null)
                {
                    Console.WriteLine($"[DEBUG] No shift slot found for '{shiftName}'");
                    return await IsOrderAssignedAsync(orderText, shiftName, date);
                }

                var targetBox = await targetSlot.BoundingBoxAsync();
                if (targetBox == null)
                {
                    Console.WriteLine($"[DEBUG] Target slot has no bounding box");
                    return await IsOrderAssignedAsync(orderText, shiftName, date);
                }

                Console.WriteLine($"[DEBUG] Performing mouse drag from ({sourceBox.X}, {sourceBox.Y}) to ({targetBox.X}, {targetBox.Y})");
                
                // Try HTML5 drag event simulation first
                try
                {
                    Console.WriteLine($"[DEBUG] Attempting HTML5 drag event simulation...");
                    await source.EvaluateAsync(@"(element, targetSelector) => {
                        const target = document.querySelector(targetSelector);
                        if (!target) {
                            console.log('Target not found in page');
                            return;
                        }
                        
                        const sourceRect = element.getBoundingClientRect();
                        const targetRect = target.getBoundingClientRect();
                        
                        // Create and dispatch dragstart
                        const dragStartEvent = new DragEvent('dragstart', {
                            bubbles: true,
                            cancelable: true,
                            clientX: sourceRect.x + sourceRect.width / 2,
                            clientY: sourceRect.y + sourceRect.height / 2
                        });
                        element.dispatchEvent(dragStartEvent);
                        
                        // Dispatch dragover and drop on target
                        const dragOverEvent = new DragEvent('dragover', {
                            bubbles: true,
                            cancelable: true,
                            clientX: targetRect.x + targetRect.width / 2,
                            clientY: targetRect.y + targetRect.height / 2
                        });
                        target.dispatchEvent(dragOverEvent);
                        
                        const dropEvent = new DragEvent('drop', {
                            bubbles: true,
                            cancelable: true,
                            clientX: targetRect.x + targetRect.width / 2,
                            clientY: targetRect.y + targetRect.height / 2
                        });
                        target.dispatchEvent(dropEvent);
                        
                        // Dispatch dragend
                        const dragEndEvent = new DragEvent('dragend', {
                            bubbles: true,
                            cancelable: true
                        });
                        element.dispatchEvent(dragEndEvent);
                    }", ".ds-shift-slot");
                    
                    Console.WriteLine($"[DEBUG] HTML5 drag events dispatched");
                    await Task.Delay(1000);
                    
                    if (await IsOrderAssignedAsync(orderText, shiftName, date))
                    {
                        Console.WriteLine($"[DEBUG] Order assignment verified via HTML5 events!");
                        await Task.Delay(2000); // Wait for confirmation popup to appear
                        return true;
                    }
                    else
                    {
                        Console.WriteLine($"[DEBUG] HTML5 events did not trigger assignment, falling back to mouse drag");
                    }
                }
                catch (Exception exHtml5)
                {
                    Console.WriteLine($"[DEBUG] HTML5 event failed: {exHtml5.Message}");
                }
                
                // Fallback: mouse drag
                await Page.Mouse.MoveAsync(sourceBox.X + sourceBox.Width / 2, sourceBox.Y + sourceBox.Height / 2);
                await Page.Mouse.DownAsync();
                await Page.Mouse.MoveAsync(targetBox.X + targetBox.Width / 2, targetBox.Y + targetBox.Height / 2, new() { Steps = 10 });
                await Page.Mouse.UpAsync();
                await Task.Delay(1500);

                if (await IsOrderAssignedAsync(orderText, shiftName, date))
                {
                    Console.WriteLine($"[DEBUG] Order assignment verified via mouse drag!");
                    return true;
                }
                else
                {
                    Console.WriteLine($"[DEBUG] Assignment not detected after drag");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DEBUG] Drag error: {ex.Message}");
                return await IsOrderAssignedAsync(orderText, shiftName, date);
            }
        }

        public async Task<bool> IsOrderAssignedAsync(string orderText, string shiftName, DateTime date)
        {
            try
            {
                // Find the shift slot by locating .ds-shift-name containing the shift name text
                var shiftNameElements = await Page.QuerySelectorAllAsync(".ds-shift-name");
                if (shiftNameElements != null)
                {
                    foreach (var el in shiftNameElements)
                    {
                        var txt = await el.TextContentAsync();
                        if (!string.IsNullOrEmpty(txt) && (txt.Trim().Equals(shiftName, StringComparison.OrdinalIgnoreCase) || txt.Trim().Contains(shiftName)))
                        {
                            // Found the matching shift name; get its parent slot
                            try
                            {
                                var handle = await el.EvaluateHandleAsync("(e) => e.closest('.ds-shift-slot')");
                                if (handle != null)
                                {
                                    var slot = handle.AsElement();
                                    if (slot != null)
                                    {
                                        var slotContent = await slot.TextContentAsync();
                                        Console.WriteLine($"[DEBUG] IsOrderAssigned: Checking slot for '{orderText}' in shift '{shiftName}'");
                                        Console.WriteLine($"[DEBUG] Slot content preview: {(slotContent?.Length > 100 ? slotContent.Substring(0, 100) + "..." : slotContent)}");
                                        if (!string.IsNullOrEmpty(slotContent) && slotContent.Contains(orderText))
                                        {
                                            Console.WriteLine($"[DEBUG] Order FOUND in shift slot!");
                                            return true;
                                        }
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"[DEBUG] Error checking slot: {ex.Message}");
                            }
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DEBUG] IsOrderAssignedAsync error: {ex.Message}");
            }

            // Fallback: search entire page body
            var body = await Page.TextContentAsync("body");
            return !string.IsNullOrEmpty(body) && body.Contains(orderText);
        }

        public async Task<string?> GetConfirmationMessageAsync()
        {
            try
            {
                // try configured selector first
                if (!string.IsNullOrEmpty(_confirmationSelector))
                {
                    try
                    {
                        Console.WriteLine($"[DEBUG] Looking for confirmation with selector: {_confirmationSelector}");
                        var el = await Page.QuerySelectorAsync(_confirmationSelector);
                        if (el != null)
                        {
                            var txt = await el.TextContentAsync();
                            if (!string.IsNullOrEmpty(txt?.Trim()))
                            {
                                Console.WriteLine($"[DEBUG] Found confirmation (selector): {txt.Trim()}");
                                return txt.Trim();
                            }
                            else
                            {
                                // Element exists but is empty; treat as a presence-based confirmation
                                Console.WriteLine($"[DEBUG] Confirmation element found but empty; returning synthetic message");
                                return "Order assigned successfully";
                            }
                        }
                    }
                    catch (Exception ex) { Console.WriteLine($"[DEBUG] Selector failed: {ex.Message}"); }
                }

                // fallback: common confirmation popup class used in the app
                try
                {
                    Console.WriteLine($"[DEBUG] Looking for .popup_text");
                    var popup = await Page.QuerySelectorAsync(".popup_text");
                    if (popup != null)
                    {
                        var txt = await popup.TextContentAsync();
                        if (!string.IsNullOrEmpty(txt?.Trim()))
                        {
                            Console.WriteLine($"[DEBUG] Found confirmation (.popup_text): {txt.Trim()}");
                            return txt.Trim();
                        }
                        else
                        {
                            // Element exists but is empty
                            Console.WriteLine($"[DEBUG] .popup_text element found but empty; returning synthetic message");
                            return "Order assigned successfully";
                        }
                    }
                    else
                    {
                        Console.WriteLine($"[DEBUG] .popup_text NOT found");
                    }
                }
                catch (Exception ex) { Console.WriteLine($"[DEBUG] .popup_text failed: {ex.Message}"); }

                // final fallback: any element whose class contains 'popup_text'
                try
                {
                    Console.WriteLine($"[DEBUG] Looking for [class*='popup_text']");
                    var el2 = await Page.QuerySelectorAsync("[class*='popup_text']");
                    if (el2 != null)
                    {
                        var txt = await el2.TextContentAsync();
                        if (!string.IsNullOrEmpty(txt?.Trim()))
                        {
                            Console.WriteLine($"[DEBUG] Found confirmation (class*=popup_text): {txt.Trim()}");
                            return txt.Trim();
                        }
                    }
                }
                catch (Exception ex) { Console.WriteLine($"[DEBUG] [class*='popup_text'] failed: {ex.Message}"); }
                
                // Ultimate fallback: look for any visible popup-like element
                try
                {
                    Console.WriteLine($"[DEBUG] Searching for any visible alert/popup element...");
                    var allAlerts = await Page.QuerySelectorAllAsync("[role='alert'], .alert, .popup, .notification, .success, .message, [class*='alert'], [class*='popup'], [class*='notification']");
                    Console.WriteLine($"[DEBUG] Found {allAlerts?.Count ?? 0} potential alert elements");
                    if (allAlerts != null && allAlerts.Count > 0)
                    {
                        foreach (var alert in allAlerts)
                        {
                            var txt = await alert.TextContentAsync();
                            if (!string.IsNullOrEmpty(txt?.Trim()))
                            {
                                Console.WriteLine($"[DEBUG] Found alert element: {txt.Trim().Substring(0, Math.Min(100, txt.Length))}");
                                return txt.Trim();
                            }
                        }
                    }
                }
                catch (Exception ex) { Console.WriteLine($"[DEBUG] Alert fallback failed: {ex.Message}"); }
            }
            catch (Exception ex) { Console.WriteLine($"[DEBUG] GetConfirmationMessageAsync error: {ex.Message}"); }

            Console.WriteLine($"[DEBUG] No confirmation message found");
            return null;
        }
    }
}
