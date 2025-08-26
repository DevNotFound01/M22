// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCSpecialEffectPacket : IMessage<GCSpecialEffectPacket>
    {
        private static readonly MessageParser<GCSpecialEffectPacket> _parser = new MessageParser<GCSpecialEffectPacket>(() => new GCSpecialEffectPacket());
        
        public static MessageParser<GCSpecialEffectPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCSpecialEffectPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint type_;
        public uint Type
        {
            get { return type_; }
            set { type_ = value; }
        }

        private uint vid_;
        public uint Vid
        {
            get { return vid_; }
            set { vid_ = value; }
        }

        public GCSpecialEffectPacket Clone() { return new GCSpecialEffectPacket(this); }

        public GCSpecialEffectPacket(GCSpecialEffectPacket other) : this()
        {
            type_ = other.type_;
            vid_ = other.vid_;
        }

        public override bool Equals(object other) { return Equals(other as GCSpecialEffectPacket); }
        
        public bool Equals(GCSpecialEffectPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCSpecialEffectPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
