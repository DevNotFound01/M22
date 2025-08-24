// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGCombatZoneRequestActionPacket : IMessage<CGCombatZoneRequestActionPacket>
    {
        private static readonly MessageParser<CGCombatZoneRequestActionPacket> _parser = new MessageParser<CGCombatZoneRequestActionPacket>(() => new CGCombatZoneRequestActionPacket());
        
        public static MessageParser<CGCombatZoneRequestActionPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGCombatZoneRequestActionPacket() { OnConstruction(); }

        partial void OnConstruction();

        private int action_;
        public int Action
        {
            get { return action_; }
            set { action_ = value; }
        }

        private int value_;
        public int Value
        {
            get { return value_; }
            set { value_ = value; }
        }

        public CGCombatZoneRequestActionPacket Clone() { return new CGCombatZoneRequestActionPacket(this); }

        public CGCombatZoneRequestActionPacket(CGCombatZoneRequestActionPacket other) : this()
        {
            action_ = other.action_;
            value_ = other.value_;
        }

        public override bool Equals(object other) { return Equals(other as CGCombatZoneRequestActionPacket); }
        
        public bool Equals(CGCombatZoneRequestActionPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGCombatZoneRequestActionPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
