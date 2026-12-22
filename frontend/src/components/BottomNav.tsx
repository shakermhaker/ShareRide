import { NavLink } from 'react-router'
import { ChatIcon, ClockIcon, PinIcon, UserIcon } from './icons'

const tabs = [
  { to: '/', label: 'Ride', Icon: PinIcon },
  { to: '/rides', label: 'Rides', Icon: ClockIcon },
  { to: '/chats', label: 'Chats', Icon: ChatIcon },
  { to: '/profile', label: 'Profile', Icon: UserIcon },
]

function BottomNav() {
  return (
    <nav aria-label="Main" className="grid flex-none grid-cols-4 border-t border-line bg-surface px-2 pt-2 pb-3">
      {tabs.map(({ to, label, Icon }) => (
        <NavLink
          key={to}
          to={to}
          className="group flex flex-col items-center gap-1 py-1.5 text-[11px] font-semibold text-muted aria-[current=page]:font-bold aria-[current=page]:text-ink"
        >
          <span className="flex h-7 items-center rounded-full px-4 group-aria-[current=page]:bg-accent">
            <Icon />
          </span>
          {label}
        </NavLink>
      ))}
    </nav>
  )
}

export default BottomNav