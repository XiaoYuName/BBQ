local class = require("Core.Class")
local UnityObject = class()

function UnityObject:ctor(gameObject)
    assert(not CS.XFramework.LuaBridge.IsNull(gameObject), "gameObject is required")
    self.gameObject = gameObject
    self.transform = gameObject.transform
end

function UnityObject:Find(path)
    local child = self.transform:Find(path)
    assert(not CS.XFramework.LuaBridge.IsNull(child), "Missing child: " .. path)
    return child.gameObject
end

function UnityObject:GetComponent(componentType, path)
    local target = path and self:Find(path) or self.gameObject
    return target:GetComponent(typeof(componentType))
end

function UnityObject:OnDestroy()
    self.gameObject = nil
    self.transform = nil
end

return UnityObject
