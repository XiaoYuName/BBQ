-- C# UISystem/AssetsManager owns resource loading. This module binds already loaded views.
local views = {}
local UISystem = {}

function UISystem.Attach(name, gameObject, module)
    assert(not views[name], "Lua view is already attached: " .. name)
    views[name] = { gameObject = gameObject, behaviour = CS.XFramework.LuaBridge.Bind(gameObject, module) }
end

function UISystem.Open(name)
    assert(views[name], "Unknown Lua view: " .. name).gameObject:SetActive(true)
end

function UISystem.Close(name)
    local view = views[name]
    if view and not CS.XFramework.LuaBridge.IsNull(view.gameObject) then view.gameObject:SetActive(false) end
end

function UISystem.Detach(name)
    local view = views[name]
    if not view then return end
    views[name] = nil
    if not CS.XFramework.LuaBridge.IsNull(view.behaviour) then view.behaviour:Unbind() end
end

function UISystem.Clear()
    local names = {}
    for name in pairs(views) do names[#names + 1] = name end
    for _, name in ipairs(names) do UISystem.Detach(name) end
end

return UISystem
