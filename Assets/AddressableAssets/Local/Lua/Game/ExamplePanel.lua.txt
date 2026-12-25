local class = require("Core.Class")
local UIBase = require("UI.Base.UIBase")
local ExamplePanel = class(UIBase)

-- Assign a Unity UI Button named 'button' and TMP_Text named 'label' in LuaBehaviour injections.
function ExamplePanel:Awake()
    self.clicks = 0
    assert(self.button and self.label, "ExamplePanel requires button/label injections")
    self:Listen(self.button, function()
        self.clicks = self.clicks + 1
        self.label.text = "Lua clicks: " .. self.clicks
    end)
end

return ExamplePanel
