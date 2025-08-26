// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGSuccessNoticePacket : IMessage<GGSuccessNoticePacket>
    {
        private static readonly MessageParser<GGSuccessNoticePacket> _parser = new MessageParser<GGSuccessNoticePacket>(() => new GGSuccessNoticePacket());
        
        public static MessageParser<GGSuccessNoticePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGSuccessNoticePacket() { OnConstruction(); }

        partial void OnConstruction();

        private int lang_id_;
        public int LangId
        {
            get { return lang_id_; }
            set { lang_id_ = value; }
        }

        private Google.Protobuf.ByteString message_;
        public Google.Protobuf.ByteString Message
        {
            get { return message_; }
            set { message_ = value; }
        }

        public GGSuccessNoticePacket Clone() { return new GGSuccessNoticePacket(this); }

        public GGSuccessNoticePacket(GGSuccessNoticePacket other) : this()
        {
            lang_id_ = other.lang_id_;
            message_ = other.message_;
        }

        public override bool Equals(object other) { return Equals(other as GGSuccessNoticePacket); }
        
        public bool Equals(GGSuccessNoticePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGSuccessNoticePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
