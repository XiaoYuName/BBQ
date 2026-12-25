local class = require("Core.Class")
local UnityObject = require("UI.Base.UnityObject")
local UIBase = class(UnityObject)

function UIBase:ctor(gameObject)
    UIBase.super.ctor(self, gameObject)
    self.cleanups = {}
end

function UIBase:Listen(button, callback)
    button.onClick:AddListener(callback)
    self.cleanups[#self.cleanups + 1] = function()
        if not CS.XFramework.LuaBridge.IsNull(button) then button.onClick:RemoveListener(callback) end
    end
end

function UIBase:AddCleanup(cleanup)
    self.cleanups[#self.cleanups + 1] = cleanup
end

function UIBase:Open()
    self.gameObject:SetActive(true)
    self.transform:SetAsLastSibling()
end

function UIBase:Close()
    self.gameObject:SetActive(false)
end

function UIBase:OnDestroy()
    for index = #self.cleanups, 1, -1 do
        local ok, err = pcall(self.cleanups[index])
        if not ok then CS.UnityEngine.Debug.LogError(err) end
    end
    self.cleanups = {}
    UIBase.super.OnDestroy(self)
end

return UIBase
