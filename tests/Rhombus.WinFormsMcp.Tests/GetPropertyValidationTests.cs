using Rhombus.WinFormsMcp.Server;

namespace Rhombus.WinFormsMcp.Tests;

/// <summary>
/// Regression tests for the winforms_get_property / winforms_wait_for_condition
/// property-name validation gate.
///
/// The documented property names are camelCase (isEnabled, automationId, itemCount, ...),
/// but the gate used to compare the lower-cased caller input against the camel-case list,
/// so every name containing an uppercase letter was rejected with
/// "Unknown property" even though AutomationHelper.GetProperty supports it.
/// </summary>
[TestFixture]
public class GetPropertyValidationTests {

    private static readonly string[] DocumentedPropertyNames = {
        "name", "automationId", "className", "controlType", "isOffscreen", "isEnabled",
        "value", "text", "isChecked", "toggleState", "isSelected", "selectedItem",
        "items", "itemCount", "boundingRectangle", "isExpanded", "min", "max", "current"
    };

    [Test]
    public void IsSupportedProperty_AcceptsEveryDocumentedName_InCanonicalCasing() {
        foreach (var name in DocumentedPropertyNames) {
            Assert.That(AutomationServer.IsSupportedProperty(name), Is.True,
                $"Documented property '{name}' must be accepted");
        }
    }

    [Test]
    public void IsSupportedProperty_IsCaseInsensitive() {
        // Names reported broken before the fix (camelCase gate vs ToLower comparison)
        Assert.That(AutomationServer.IsSupportedProperty("isEnabled"), Is.True);
        Assert.That(AutomationServer.IsSupportedProperty("automationId"), Is.True);
        Assert.That(AutomationServer.IsSupportedProperty("ischecked"), Is.True);
        Assert.That(AutomationServer.IsSupportedProperty("TOGGLESTATE"), Is.True);
        Assert.That(AutomationServer.IsSupportedProperty("ItemCount"), Is.True);
        Assert.That(AutomationServer.IsSupportedProperty("isOffscreen"), Is.True);
        Assert.That(AutomationServer.IsSupportedProperty("BOUNDINGRECTANGLE"), Is.True);
    }

    [Test]
    public void IsSupportedProperty_RejectsUnknownNames() {
        Assert.That(AutomationServer.IsSupportedProperty("enabled"), Is.False);
        Assert.That(AutomationServer.IsSupportedProperty("isChecked "), Is.False,
            "Surrounding whitespace must not be silently trimmed");
        Assert.That(AutomationServer.IsSupportedProperty(string.Empty), Is.False);
    }
}
