// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGItemAwardInformerPacket : IMessage<DGItemAwardInformerPacket>
    {
        private static readonly MessageParser<DGItemAwardInformerPacket> _parser = new MessageParser<DGItemAwardInformerPacket>(() => new DGItemAwardInformerPacket());
        
        public static MessageParser<DGItemAwardInformerPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGItemAwardInformerPacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString login_;
        public Google.Protobuf.ByteString Login
        {
            get { return login_; }
            set { login_ = value; }
        }

        private Google.Protobuf.ByteString command_;
        public Google.Protobuf.ByteString Command
        {
            get { return command_; }
            set { command_ = value; }
        }

        private uint vnum_;
        public uint Vnum
        {
            get { return vnum_; }
            set { vnum_ = value; }
        }

        public DGItemAwardInformerPacket Clone() { return new DGItemAwardInformerPacket(this); }

        public DGItemAwardInformerPacket(DGItemAwardInformerPacket other) : this()
        {
            login_ = other.login_;
            command_ = other.command_;
            vnum_ = other.vnum_;
        }

        public override bool Equals(object other) { return Equals(other as DGItemAwardInformerPacket); }
        
        public bool Equals(DGItemAwardInformerPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGItemAwardInformerPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
