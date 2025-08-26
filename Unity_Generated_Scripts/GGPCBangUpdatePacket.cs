// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGPCBangUpdatePacket : IMessage<GGPCBangUpdatePacket>
    {
        private static readonly MessageParser<GGPCBangUpdatePacket> _parser = new MessageParser<GGPCBangUpdatePacket>(() => new GGPCBangUpdatePacket());
        
        public static MessageParser<GGPCBangUpdatePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGPCBangUpdatePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint pc_bang_id_;
        public uint PcBangId
        {
            get { return pc_bang_id_; }
            set { pc_bang_id_ = value; }
        }

        public GGPCBangUpdatePacket Clone() { return new GGPCBangUpdatePacket(this); }

        public GGPCBangUpdatePacket(GGPCBangUpdatePacket other) : this()
        {
            pc_bang_id_ = other.pc_bang_id_;
        }

        public override bool Equals(object other) { return Equals(other as GGPCBangUpdatePacket); }
        
        public bool Equals(GGPCBangUpdatePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGPCBangUpdatePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
