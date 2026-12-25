local class = require("Core.Class")
local EventBus = class()

function EventBus:ctor()
    self.listeners = {}
end

function EventBus:On(topic, callback)
    assert(type(callback) == "function", "callback must be a function")
    local list = self.listeners[topic] or {}
    self.listeners[topic] = list
    local subscription = { callback = callback, active = true }
    list[#list + 1] = subscription
    -- Call this cleanup function from Shutdown/OnDestroy.
    return function()
        if not subscription.active then return end
        subscription.active = false
        for index, item in ipairs(list) do
            if item == subscription then table.remove(list, index); break end
        end
    end
end

function EventBus:Emit(topic, ...)
    local snapshot = {}
    for index, item in ipairs(self.listeners[topic] or {}) do snapshot[index] = item end
    for _, item in ipairs(snapshot) do
        if item.active then item.callback(...) end
    end
end

function EventBus:Clear()
    for _, list in pairs(self.listeners) do
        for _, item in ipairs(list) do item.active = false end
    end
    self.listeners = {}
end

return EventBus
