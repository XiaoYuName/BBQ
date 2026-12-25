local class = require("Core.Class")
local UnityObject = require("UI.Base.UnityObject")
local ExampleBehaviour = class(UnityObject)

function ExampleBehaviour:Awake()
    self.elapsed = 0
end

function ExampleBehaviour:Start()
    CS.XFramework.LuaBridge.Log("ExampleBehaviour started: " .. self.gameObject.name)
end

function ExampleBehaviour:Update(deltaTime)
    self.elapsed = self.elapsed + deltaTime
end

return ExampleBehaviour
