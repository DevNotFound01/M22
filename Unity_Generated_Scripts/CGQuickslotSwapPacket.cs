// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGQuickslotSwapPacket : IMessage<CGQuickslotSwapPacket>
    {
        private static readonly MessageParser<CGQuickslotSwapPacket> _parser = new MessageParser<CGQuickslotSwapPacket>(() => new CGQuickslotSwapPacket());
        
        public static MessageParser<CGQuickslotSwapPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGQuickslotSwapPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint pos_;
        public uint Pos
        {
            get { return pos_; }
            set { pos_ = value; }
        }

        private uint change_pos_;
        public uint ChangePos
        {
            get { return change_pos_; }
            set { change_pos_ = value; }
        }

        public CGQuickslotSwapPacket Clone() { return new CGQuickslotSwapPacket(this); }

        public CGQuickslotSwapPacket(CGQuickslotSwapPacket other) : this()
        {
            pos_ = other.pos_;
            change_pos_ = other.change_pos_;
        }

        public override bool Equals(object other) { return Equals(other as CGQuickslotSwapPacket); }
        
        public bool Equals(CGQuickslotSwapPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGQuickslotSwapPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
