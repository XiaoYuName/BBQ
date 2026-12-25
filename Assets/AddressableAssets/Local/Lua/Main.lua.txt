local EventBus = require("Core.EventBus")
local UISystem = require("UI.UISystem")
local events = EventBus()
local unsubscribe
local Main = {}

function Main.Init()
    unsubscribe = events:On("template.click", function(count)
        CS.XFramework.LuaBridge.Log("Welcome button clicks: " .. count)
    end)
    CS.XFramework.LuaBridge.Log("Main ready")
end

function Main.OnMessage(topic, value)
    events:Emit(topic, value)
end

-- Optional: Main.Update(deltaTime), Main.FixedUpdate(deltaTime), Main.LateUpdate(deltaTime).
function Main.Shutdown()
    if unsubscribe then unsubscribe(); unsubscribe = nil end
    UISystem.Clear()
    events:Clear()
end

return Main
