// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGMessengerAddByVIDPacket : IMessage<CGMessengerAddByVIDPacket>
    {
        private static readonly MessageParser<CGMessengerAddByVIDPacket> _parser = new MessageParser<CGMessengerAddByVIDPacket>(() => new CGMessengerAddByVIDPacket());
        
        public static MessageParser<CGMessengerAddByVIDPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGMessengerAddByVIDPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint vid_;
        public uint Vid
        {
            get { return vid_; }
            set { vid_ = value; }
        }

        public CGMessengerAddByVIDPacket Clone() { return new CGMessengerAddByVIDPacket(this); }

        public CGMessengerAddByVIDPacket(CGMessengerAddByVIDPacket other) : this()
        {
            vid_ = other.vid_;
        }

        public override bool Equals(object other) { return Equals(other as CGMessengerAddByVIDPacket); }
        
        public bool Equals(CGMessengerAddByVIDPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGMessengerAddByVIDPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
